using Pure.Primitives.Abstractions.Char;
using Pure.Primitives.Materialized.Char;

namespace Pure.Primitives.Materialized.Tests.Char;

using Char = Primitives.Char.Char;

public sealed record MaterializedCharTests
{
    [Fact]
    public void MaterializeCorrectly()
    {
        IEnumerable<char> chars =
        [
            .. Enumerable.Range(char.MinValue, char.MaxValue).Select(x => (char)x),
        ];

        IEnumerable<char> materializedChars = chars
            .Select(x => new Char(x))
            .Select(x => new MaterializedChar(x).Value);

        Assert.Equal(chars, materializedChars);
    }

    [Fact]
    public void EvaluateOnEachValueReadOnly()
    {
        CountingChar source = new CountingChar();
        MaterializedChar materialized = new MaterializedChar(source);
        Assert.Equal(0, source.Reads);

        _ = materialized.Value;
        Assert.Equal(1, source.Reads);

        _ = materialized.Value;
        Assert.Equal(2, source.Reads);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedChar(new Char('A')).Equals(
                new MaterializedChar(new Char('A'))
            )
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedChar(new Char('A')).Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedChar(new Char('A')).GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedChar(new Char('A')).ToString()
        );
    }

    private sealed record CountingChar : IChar
    {
        public int Reads { get; private set; }

        public char CharValue
        {
            get
            {
                Reads++;
                return 'A';
            }
        }
    }
}
