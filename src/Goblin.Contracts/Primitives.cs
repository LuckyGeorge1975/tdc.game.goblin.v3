using System.Collections;
using System.Globalization;
using System.Text;

namespace Goblin.Contracts;

/// <summary>Published source binding; these constants do not register an executable rules engine.</summary>
public static class ContractBaseline
{
    public const string Commit = "8ac297cbafa8f4b54207af90b9360183dfa60585";
    public const string ContractVersion = "goblin.contracts.v1";
}

public readonly record struct IdText
{
    private readonly string _value;
    public IdText(string value) { ScalarRules.RequireId(value); _value = value; }
    public string Value => _value ?? throw new InvalidOperationException("Uninitialized IdText.");
    public override string ToString() => Value;
}

/// <summary>A defensive immutable copy, including when its source is an array or mutable list.</summary>
public sealed class Seq<T> : IReadOnlyList<T>, IEquatable<Seq<T>>
{
    private readonly T[] _items;
    public Seq(IEnumerable<T> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        _items = items.ToArray();
        if (_items.Any(item => item is null)) throw new ArgumentException("Null sequence element.", nameof(items));
    }
    public static Seq<T> Empty { get; } = new(Array.Empty<T>());
    public int Count => _items.Length;
    public T this[int index] => _items[index];
    public T[] ToArray() => (T[])_items.Clone();
    public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)_items).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    public bool Equals(Seq<T>? other) => other is not null && _items.SequenceEqual(other._items);
    public override bool Equals(object? obj) => obj is Seq<T> other && Equals(other);
    public override int GetHashCode() { var hash = new HashCode(); foreach (var item in _items) hash.Add(item); return hash.ToHashCode(); }
}

public sealed class Bytes : IEquatable<Bytes>
{
    private readonly byte[] _value;
    public Bytes(ReadOnlySpan<byte> value) => _value = value.ToArray();
    public int Length => _value.Length;
    public byte[] ToArray() => (byte[])_value.Clone();
    public bool Equals(Bytes? other) => other is not null && _value.AsSpan().SequenceEqual(other._value);
    public override bool Equals(object? obj) => obj is Bytes other && Equals(other);
    public override int GetHashCode() { var hash = new HashCode(); foreach (var value in _value) hash.Add(value); return hash.ToHashCode(); }
}

public abstract record Option<T>
{
    private protected Option() { }
    public sealed record NoneCase : Option<T>;
    public sealed record SomeCase : Option<T>
    {
        public SomeCase(T value) { ArgumentNullException.ThrowIfNull(value); Value = value; }
        public T Value { get; }
    }
    public static Option<T> None { get; } = new NoneCase();
    public static Option<T> Some(T value) => new SomeCase(value);
}

internal static class ScalarRules
{
    internal static readonly UTF8Encoding Utf8 = new(false, true);
    internal static void RequireId(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        static bool Alphanumeric(char c) => c is >= 'A' and <= 'Z' or >= 'a' and <= 'z' or >= '0' and <= '9';
        if (value.Length is < 1 or > 96 || !Alphanumeric(value[0]) || value.Any(c => !Alphanumeric(c) && c is not ('.' or '_' or ':' or '-')))
            throw new ArgumentException("ID must match [A-Za-z0-9][A-Za-z0-9._:-]{0,95}.", nameof(value));
    }
    internal static void RequireDigest(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.Length != 64 || value.Any(c => c is not (>= '0' and <= '9') and not (>= 'a' and <= 'f')))
            throw new ArgumentException("Digest requires 64 lowercase hexadecimal digits.", nameof(value));
    }
    internal static bool Decimal(string text, bool signed)
    {
        if (text == "0") return true;
        var first = signed && text.StartsWith('-') ? 1 : 0;
        return text.Length > first && text[first] is >= '1' and <= '9' && text.AsSpan(first + 1).IndexOfAnyExceptInRange('0', '9') < 0;
    }
    internal static void Unicode(string value) => _ = Utf8.GetByteCount(value);
}
