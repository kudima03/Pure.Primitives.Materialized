using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Bool;
using MaterializedBool = Pure.Primitives.Materialized.Bool.MaterializedBool;

namespace Pure.Primitives.Materialized.Tests.Bool;

public sealed record MaterializedBoolTests
{
    [Fact]
    public void MaterializeCorrectlyOnTrue()
    {
        Assert.True(new MaterializedBool(new True()).Value);
    }

    [Fact]
    public void MaterializeCorrectlyOnFalse()
    {
        Assert.False(new MaterializedBool(new False()).Value);
    }

    [Fact]
    public void EvaluateOnEachValueReadOnly()
    {
        CountingBool source = new CountingBool();
        MaterializedBool materialized = new MaterializedBool(source);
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
            new MaterializedBool(new True()).Equals(new MaterializedBool(new True()))
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedBool(new True()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedBool(new True()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedBool(new True()).ToString()
        );
    }

    private sealed record CountingBool : IBool
    {
        public int Reads { get; private set; }

        public bool BoolValue
        {
            get
            {
                Reads++;
                return true;
            }
        }
    }
}
