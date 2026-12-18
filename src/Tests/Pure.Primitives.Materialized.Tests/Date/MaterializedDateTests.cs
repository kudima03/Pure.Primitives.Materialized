using Pure.Primitives.Date;
using MaterializedDate = Pure.Primitives.Materialized.Date.MaterializedDate;

namespace Pure.Primitives.Materialized.Tests.Date;

using Date = Primitives.Date.Date;

public sealed record MaterializedDateTests
{
    [Fact]
    public void MaterializeCorrectly()
    {
        DateOnly currentDate = DateOnly.FromDateTime(System.DateTime.Today);

        Assert.Equal(currentDate, new MaterializedDate(new Date(currentDate)).Value);
    }

    [Fact]
    public void EvaluateOnEachValueReadOnly()
    {
        CountingNumber<ushort>[] components =
        [
            .. Enumerable.Range(0, 3).Select(_ => new CountingNumber<ushort>(1)),
        ];
        MaterializedDate materialized = new MaterializedDate(
            new UnvalidatedDateTime
            {
                Day = components[0],
                Month = components[1],
                Year = components[2],
            }
        );
        Assert.All(components, component => Assert.Equal(0, component.Reads));

        _ = materialized.Value;
        Assert.All(components, component => Assert.Equal(1, component.Reads));

        _ = materialized.Value;
        Assert.All(components, component => Assert.Equal(2, component.Reads));
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedDate(new CurrentDate()).Equals(
                new MaterializedDate(new CurrentDate())
            )
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedDate(new CurrentDate()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedDate(new CurrentDate()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedDate(new CurrentDate()).ToString()
        );
    }
}
