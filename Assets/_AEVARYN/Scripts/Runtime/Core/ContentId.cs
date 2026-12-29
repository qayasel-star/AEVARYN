using System;

namespace AEVARYN.Core
{
    [Serializable]
    public readonly struct ContentId : IEquatable<ContentId>
    {
        public string Value { get; }

        public ContentId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Content ID cannot be empty.", nameof(value));

            Value = value.Trim();
        }

        public bool Equals(ContentId other) =>
            string.Equals(Value, other.Value, StringComparison.Ordinal);

        public override bool Equals(object obj) =>
            obj is ContentId other && Equals(other);

        public override int GetHashCode() =>
            Value == null ? 0 : StringComparer.Ordinal.GetHashCode(Value);

        public override string ToString() => Value ?? string.Empty;

        public static bool operator ==(ContentId left, ContentId right) => left.Equals(right);
        public static bool operator !=(ContentId left, ContentId right) => !left.Equals(right);
    }
}
