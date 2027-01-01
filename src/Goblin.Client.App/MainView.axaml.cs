using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Goblin.Client.Core;
using Goblin.Contracts;

namespace Goblin.Client.App;

public sealed partial class MainView : UserControl
{
    private const double NarrowWidth = 700;

    private Func<Task>? _primary;
    private PhaseEndOffer? _phaseEnd;
    private string? _error;
    private bool _started;

    public MainView(MatchController controller)
    {
        Controller = controller;
        InitializeComponent();
        controller.Changed += Render;
        Map.Activated += hex => Run(() => Controller.ActivateAsync(hex));
        PrimaryButton.Click += (_, _) => { if (_primary is { } action) Run(action); };
        CancelButton.Click += (_, _) => Run(Controller.CancelAsync);
        EndPhaseButton.Click += (_, _) => { if (_phaseEnd is { } offer) Run(() => Controller.EndPhaseAsync(offer)); };
        RestartButton.Click += (_, _) => Run(Controller.RestartAsync);
        ZoomInButton.Click += (_, _) => Map.ZoomAt(Map.Bounds.Center - Map.Bounds.Position, 1.25);
        ZoomOutButton.Click += (_, _) => Map.ZoomAt(Map.Bounds.Center - Map.Bounds.Position, 0.8);
        FitButton.Click += (_, _) => Map.Fit();
        AddHandler(KeyDownEvent, OnEscape, RoutingStrategies.Bubble);
        SizeChanged += (_, e) => Arrange(e.NewSize.Width < NarrowWidth);
    }

    public MatchController Controller { get; }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        if (_started) return;
        _started = true;
        Run(Controller.StartAsync);
        Map.Focus();
    }

    private void OnEscape(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape) return;
        e.Handled = true;
        Run(Controller.CancelAsync);
    }

    private void Arrange(bool narrow)
    {
        Body.ColumnDefinitions = new ColumnDefinitions(narrow ? "*" : "*,320");
        Body.RowDefinitions = new RowDefinitions(narrow ? "3*,2*" : "*");
        Grid.SetColumn(Side, narrow ? 0 : 1);
        Grid.SetRow(Side, narrow ? 1 : 0);
    }

    // UI event boundary: a failing host call is shown instead of ending the application.
    private async void Run(Func<Task> action)
    {
        _error = null;
        try { await action(); }
        catch (OperationCanceledException) { }
        catch (Exception error)
        {
            _error = $"Fehler: {error.Message}";
            Render();
        }
    }

    private void Render()
    {
        var flow = Controller.Flow;
        var seat = Controller.ActiveViewSeat;
        var view = flow.View;
        var selected = view?.Units.FirstOrDefault(u => u.Id == flow.SelectedUnit);

        Header.Text = view?.Turn switch
        {
            TurnState.RunningCase running =>
                $"Ziel: Alle Gegner ausschalten · Ansicht Seite {seat.Value} · Am Zug: {running.Stamp.ActiveSeat.Value}"
                + $" · {Texts.Phase(running.Stamp.Phase)} · Runde {running.Stamp.Round}",
            TurnState.FinishedCase finished => $"Spielende: {Texts.Outcome(finished.Outcome)}",
            _ => "Verbinde …",
        };

        UnitInfo.Text = selected is null ? "Eigene Einheit wählen." : Describe(selected);
        PreviewInfo.Text = flow.Preview is { } preview ? Texts.Preview(preview) : Hint(view, selected);
        NoticeInfo.Text = _error ?? (flow.Notice is { } notice ? Texts.Notice(notice) : "");
        LogText.Text = string.Join('\n', Controller.Log.Reverse().Take(100));

        var finishedMatch = view?.Turn is TurnState.FinishedCase;
        var (label, action) = Primary(flow);
        _primary = action;
        PrimaryButton.Content = label;
        PrimaryButton.IsEnabled = action is not null;
        CancelButton.IsEnabled = selected is not null && !flow.IsSubmitting;

        _phaseEnd = Controller.HandoverTo is null ? flow.PhaseEnd : null;
        EndPhaseButton.IsEnabled = _phaseEnd is not null;
        EndPhaseButton.Content = view?.Turn is TurnState.RunningCase turn
            ? $"{Texts.Phase(turn.Stamp.Phase)} beenden" : "Phase beenden";
        EndPhaseButton.IsVisible = !finishedMatch;

        Map.Show(Controller);
    }

    private (string Label, Func<Task>? Action) Primary(GameFlow flow)
    {
        if (flow.View?.Turn is TurnState.FinishedCase) return ("Neu starten", Controller.RestartAsync);
        if (flow.CanRetry) return ("Erneut senden", Controller.RetryAsync);
        if (flow.Notice is Notice.RejoinRequired) return ("Neu verbinden", Controller.RejoinAsync);
        if (Controller.HandoverTo is { } next)
            return ($"An Seite {next.Value} übergeben", () => Controller.SwitchSeatAsync(next));
        var label = flow.Preview is ActionPreview.Attack ? "Feuern" : "Bewegen";
        return (label, flow.CanConfirm ? Controller.ConfirmAsync : null);
    }

    private static string Hint(PlayerView? view, UnitView? selected) =>
        selected is null || view?.Turn is not TurnState.RunningCase running ? ""
        : running.Stamp.Phase == Phase.Fire ? "Gegnerisches Fahrzeug als Ziel wählen."
        : MatchController.MovementSpent(view, selected.Id, running.Stamp) ? "Bewegung für diese Phase bereits verbraucht."
        : "Markiertes Feld als Ziel wählen.";

    private static string Describe(UnitView unit)
    {
        var text = $"{Texts.Name(unit)} ({unit.Id.Value})\nStatus: {(Units.IsDisabled(unit) ? "deaktiviert" : Units.IsDestroyed(unit) ? "zerstört" : "einsatzbereit")}";
        if (unit.Stats is not Fact<UnitStatsView>.KnownCase { Value: var stats }) return text;
        text += $"\nVerteidigung {Texts.Value(stats.Defense)} · Bewegung {Texts.Value(stats.MovementBudget)}";
        if (stats.GevBudget is Fact<uint>.KnownCase gev) text += $"+{gev.Value}";
        foreach (var ability in stats.Abilities)
            text += $"\nWaffe: Angriff {Texts.Value(ability.Attack)}, Reichweite {Texts.Value(ability.Range)}, "
                + $"Schüsse übrig {Texts.Value(ability.UsesRemaining)}";
        return text;
    }
}
