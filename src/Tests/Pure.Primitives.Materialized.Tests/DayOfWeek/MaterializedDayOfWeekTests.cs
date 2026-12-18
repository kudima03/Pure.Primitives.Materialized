using Pure.Primitives.Abstractions.DayOfWeek;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.DayOfWeek;
using Pure.Primitives.Number;
using MaterializedDayOfWeek = Pure.Primitives.Materialized.DayOfWeek.MaterializedDayOfWeek;

namespace Pure.Primitives.Materialized.Tests.DayOfWeek;

public sealed record MaterializedDayOfWeekTests
{
    [Fact]
    public void MaterializeMonday()
    {
        Assert.Equal(
            System.DayOfWeek.Monday,
            new MaterializedDayOfWeek(new Monday()).Value
        );
    }

    [Fact]
    public void MaterializeTuesday()
    {
        Assert.Equal(
            System.DayOfWeek.Tuesday,
            new MaterializedDayOfWeek(new Tuesday()).Value
        );
    }

    [Fact]
    public void MaterializeWednesday()
    {
        Assert.Equal(
            System.DayOfWeek.Wednesday,
            new MaterializedDayOfWeek(new Wednesday()).Value
        );
    }

    [Fact]
    public void MaterializeThursday()
    {
        Assert.Equal(
            System.DayOfWeek.Thursday,
            new MaterializedDayOfWeek(new Thursday()).Value
        );
    }

    [Fact]
    public void MaterializeFriday()
    {
        Assert.Equal(
            System.DayOfWeek.Friday,
            new MaterializedDayOfWeek(new Friday()).Value
        );
    }

    [Fact]
    public void MaterializeSaturday()
    {
        Assert.Equal(
            System.DayOfWeek.Saturday,
            new MaterializedDayOfWeek(new Saturday()).Value
        );
    }

    [Fact]
    public void MaterializeSunday()
    {
        Assert.Equal(
            System.DayOfWeek.Sunday,
            new MaterializedDayOfWeek(new Sunday()).Value
        );
    }

    [Theory]
    [InlineData(0)]
    [InlineData(8)]
    [InlineData(ushort.MaxValue)]
    public void ThrowExceptionOnInvalidDayNumber(int dayNumber)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() =>
            new MaterializedDayOfWeek(
                new UnvalidatedDayOfWeek(new UShort((ushort)dayNumber))
            ).Value
        );

        Assert.Equal("DayNumberValue is out of range.", exception.Message);
    }

    [Fact]
    public void EvaluateOnEachValueReadOnly()
    {
        CountingNumber<ushort> dayNumber = new CountingNumber<ushort>(1);
        MaterializedDayOfWeek materialized = new MaterializedDayOfWeek(
            new UnvalidatedDayOfWeek(dayNumber)
        );
        Assert.Equal(0, dayNumber.Reads);

        _ = materialized.Value;
        Assert.Equal(1, dayNumber.Reads);

        _ = materialized.Value;
        Assert.Equal(2, dayNumber.Reads);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedDayOfWeek(new Monday()).Equals(
                new MaterializedDayOfWeek(new Monday())
            )
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedDayOfWeek(new Monday()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedDayOfWeek(new Monday()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedDayOfWeek(new Monday()).ToString()
        );
    }

    private sealed record UnvalidatedDayOfWeek : IDayOfWeek
    {
        public UnvalidatedDayOfWeek(INumber<ushort> dayNumberValue)
        {
            DayNumberValue = dayNumberValue;
        }

        public INumber<ushort> DayNumberValue { get; }
    }
}
