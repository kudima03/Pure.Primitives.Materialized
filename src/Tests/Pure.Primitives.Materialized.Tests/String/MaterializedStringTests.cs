using System.Collections;
using Pure.Primitives.Abstractions.Char;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.String;
using MaterializedString = Pure.Primitives.Materialized.String.MaterializedString;

namespace Pure.Primitives.Materialized.Tests.String;

using String = Primitives.String.String;

public sealed record MaterializedStringTests
{
    [Fact]
    public void MaterializeCorrectly()
    {
        char[] randomChars =
        [
            .. Enumerable.Range(char.MinValue, char.MaxValue).Select(x => (char)x),
        ];
        string randomString = new string(randomChars);

        Assert.Equal(
            randomString,
            new MaterializedString(new String(randomString)).Value
        );
    }

    [Fact]
    public void EvaluateOnEachValueReadOnly()
    {
        CountingString source = new CountingString();
        MaterializedString materialized = new MaterializedString(source);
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
            new MaterializedString(new EmptyString()).Equals(
                new MaterializedString(new EmptyString())
            )
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedString(new EmptyString()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedString(new EmptyString()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedString(new EmptyString()).ToString()
        );
    }

    private sealed record CountingString : IString
    {
        public int Reads { get; private set; }

        public string TextValue
        {
            get
            {
                Reads++;
                return string.Empty;
            }
        }

        public IEnumerator<IChar> GetEnumerator()
        {
            throw new NotSupportedException();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
