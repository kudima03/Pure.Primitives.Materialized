using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Materialized.Guid;

namespace Pure.Primitives.Materialized.Tests.Guid;

using Guid = Primitives.Guid.Guid;

public sealed record MaterializedGuidTests
{
    [Fact]
    public void MaterializeIntCorrectly()
    {
        IEnumerable<System.Guid> guids =
        [
            .. Enumerable.Range(0, 100).Select(_ => System.Guid.NewGuid()),
        ];

        IEnumerable<System.Guid> materializedGuids = guids
            .Select(x => new Guid(x))
            .Select(x => new MaterializedGuid(x).Value);

        Assert.Equal(guids, materializedGuids);
    }

    [Fact]
    public void EvaluateOnEachValueReadOnly()
    {
        CountingGuid source = new CountingGuid();
        MaterializedGuid materialized = new MaterializedGuid(source);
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
            new MaterializedGuid(new Guid()).Equals(new MaterializedGuid(new Guid()))
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedGuid(new Guid()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedGuid(new Guid()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedGuid(new Guid()).ToString()
        );
    }

    private sealed record CountingGuid : IGuid
    {
        public int Reads { get; private set; }

        public System.Guid GuidValue
        {
            get
            {
                Reads++;
                return System.Guid.Empty;
            }
        }
    }
}
