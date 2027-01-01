using Goblin.Contracts;

namespace Goblin.Runtime;

public sealed partial class LocalMatch
{
    private sealed class Session(LocalMatch match, Seat seat) : IGameSession
    {
        private WriterBindingId? writer;

        public ValueTask<JoinResult> JoinAsync(JoinRequest request, CancellationToken cancellationToken = default)
        {
            lock (match.gate)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return new(Join(request));
            }
        }

        private JoinResult Join(JoinRequest request)
        {
            if (RequestSize.CheckPublic(request, match.limits) is { } refusal)
                return new JoinResult.RequestRefusedCase(refusal);
            if (request.ContractVersion != ContractVersion)
                return new JoinResult.RequestRefusedCase(RequestRefusalCode.UnsupportedContractVersion);
            if (match.closed || request.MatchId != match.MatchId)
                return new JoinResult.MatchUnavailableCase();
            if (request.SeatId != seat.Id)
                return new JoinResult.RequestRefusedCase(RequestRefusalCode.Unauthorized);

            var previous = seat.Status;
            var previousWriter = seat.Writer;
            // A read-only join observes this session without changing its existing binding.
            if (request.Mode is JoinMode.WriterCase)
            {
                writer = new WriterBindingId(Guid.NewGuid());
                seat.Writer = writer;
            }
            seat.Connected = true;
            if (seat.Status != previous || seat.Writer != previousWriter)
                match.PublishStatus(seat);

            return new JoinResult.JoinedCase(match.SnapshotFor(seat, writer), ContractVersion);
        }

        public ValueTask<SubmitResult> SubmitAsync(CommandEnvelope envelope, CancellationToken cancellationToken = default)
        {
            lock (match.gate)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return new(Submit(envelope));
            }
        }

        private SubmitResult Submit(CommandEnvelope request)
        {
            if (RequestSize.CheckPublic(request, match.limits) is { } refusal)
                return new SubmitResult.RequestRefusedCase(refusal);
            if (writer is null)
                return new SubmitResult.RequestRefusedCase(RequestRefusalCode.Unauthorized);
            if (writer != seat.Writer)
                return new SubmitResult.RequestRefusedCase(RequestRefusalCode.WriterReplaced);
            if (match.closed || request.MatchId != match.MatchId)
                return new SubmitResult.MatchUnavailableCase();
            if (request.SeatId != seat.Id)
                return new SubmitResult.RequestRefusedCase(RequestRefusalCode.Unauthorized);
            if (request.RuntimeEpoch != match.stamp.Epoch)
                return new SubmitResult.RequestRefusedCase(RequestRefusalCode.HistoryChanged);
            if (seat.Receipts.TryGetValue(request.ClientSeq, out var known))
                return known.Request == request
                    ? new SubmitResult.ReceiptCase(known.Receipt)
                    : new SubmitResult.ConflictCase(request.ClientSeq);
            if (request.ClientSeq != seat.NextSequence)
                return new SubmitResult.OutOfOrderCase(seat.NextSequence);

            var nextSequence = checked(seat.NextSequence + 1);
            var reference = new ReceiptRef(request.MatchId, request.RuntimeEpoch, seat.Id, request.ClientSeq);
            var version = match.Version;
            var receipt = request.ExpectedStateVersion == version
                ? Apply(request.Command, reference, version)
                : new SubmitReceipt.StaleCase(reference, request.ExpectedStateVersion, version);
            seat.Receipts.Add(request.ClientSeq, new(request, receipt));
            seat.NextSequence = nextSequence;
            return new SubmitResult.ReceiptCase(receipt);
        }

        private SubmitReceipt Apply(Command command, ReceiptRef reference, ulong version) =>
            match.rules.Apply(match.state, seat.Id, command) switch
            {
                ApplyResult.AppliedCase(var step) => new SubmitReceipt.AcceptedCase(reference,
                    match.rules.Summarize(step.Next).StateVersion, match.Commit(seat, step)),
                ApplyResult.RejectedCase(var rejection) => new SubmitReceipt.RejectedCase(reference, version, rejection),
                _ => throw new InvalidOperationException("Unknown rule result.")
            };

        public ValueTask<QueryResult> QueryAsync(QueryEnvelope envelope, CancellationToken cancellationToken = default)
        {
            lock (match.gate)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return new(ExecuteQuery(envelope));
            }
        }

        private QueryResult ExecuteQuery(QueryEnvelope request)
        {
            if (RequestSize.CheckPublic(request, match.limits) is { } refusal)
                return new QueryResult.RequestRefusedCase(refusal);
            if (match.closed || request.MatchId != match.MatchId)
                return new QueryResult.MatchUnavailableCase();
            if (request.SeatId != seat.Id)
                return new QueryResult.RequestRefusedCase(RequestRefusalCode.Unauthorized);
            if (request.Runtime != match.stamp)
                return new QueryResult.StaleRuntimeCase(request.Runtime, match.stamp);
            if (request.StateVersion != match.Version)
                return new QueryResult.StaleQueryCase(request.StateVersion, match.Version);

            var rules = match.rules;
            var state = match.state;
            var actor = seat.Id;
            // The bound First Contact profile is open. Rules already check seat-specific actors and action rights.
            return request.Query switch
            {
                Query.AreasCase(var area) => rules.QueryAreas(state, actor, area) switch
                {
                    AreaQueryResult.Success(var result) => Success(new QueryPayload.AreasCase(result)),
                    AreaQueryResult.Rejected(var reason) => new QueryResult.RejectedCase(reason),
                    _ => throw new InvalidOperationException("Unknown area result.")
                },
                Query.LegalActionsCase(var unit) => rules.LegalActions(state, actor, unit) switch
                {
                    LegalActionsQueryResult.Success(var result) => Success(new QueryPayload.LegalActionsCase(result)),
                    LegalActionsQueryResult.Rejected(var reason) => new QueryResult.RejectedCase(reason),
                    _ => throw new InvalidOperationException("Unknown actions result.")
                },
                Query.ValidateAttackCase(var contributions, var target) =>
                    Success(new QueryPayload.AttackLegalityCase(rules.ValidateAttack(state, actor, contributions, target))),
                Query.ValidateMoveCase(var unit, var path) =>
                    Success(new QueryPayload.MovementLegalityCase(rules.ValidateMove(state, actor, unit, path))),
                Query.ValidateRamCase(var unit, var target, var path) =>
                    Success(new QueryPayload.MovementLegalityCase(rules.ValidateRam(state, actor, unit, target, path))),
                _ => new QueryResult.RequestRefusedCase(RequestRefusalCode.UnsupportedVariant)
            };
        }

        private QueryResult Success(QueryPayload payload)
        {
            var view = match.projector.Project(match.state, match.MatchId, seat.Id);
            return new QueryResult.SuccessCase(view.StateVersion, match.hashView(view), payload, match.stamp);
        }

        public SessionStatus ProjectStatus(SessionStatus status) => LocalMatch.ProjectStatus(status, seat, writer);

        public ValueTask<SubscribeResult> SubscribeAsync(Option<Cursor> afterCursor, CancellationToken cancellationToken = default)
        {
            lock (match.gate)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (afterCursor is null)
                    return new(new SubscribeResult.RequestRefusedCase(RequestRefusalCode.InvalidFrame));
                if (afterCursor is Option<Cursor>.SomeCase requested &&
                    RequestSize.CheckPublic(requested.Value, match.limits) is { } refusal)
                    return new(new SubscribeResult.RequestRefusedCase(refusal));
                if (match.closed)
                    return new(new SubscribeResult.MatchUnavailableCase());

                var subscription = new Subscription(match.gate, seat, this);
                var cut = seat.Cursor;
                if (afterCursor is Option<Cursor>.SomeCase { Value: var cursor } && cursor.Epoch == cut.Epoch &&
                    cursor.Position <= cut.Position && cut.Position - cursor.Position <= (ulong)seat.Replay.Count)
                {
                    foreach (var (position, item) in seat.Replay)
                        if (position > cursor.Position)
                            subscription.Push(item);
                }
                else
                {
                    subscription.Push(new StreamItem.SnapshotCase(match.SnapshotFor(seat, writer)));
                }
                subscription.Push(new StreamItem.SynchronizedCase(cut, match.Status, NoClock));
                seat.Subscribers.Add(subscription);
                return new(new SubscribeResult.SubscribedCase(subscription));
            }
        }
    }
}
