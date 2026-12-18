using Pure.Primitives.DateTime;
using Pure.Primitives.Number;
using RandomDataGenerator.FieldOptions;
using RandomDataGenerator.Randomizers;
using MaterializedDateTime = Pure.Primitives.Materialized.DateTime.MaterializedDateTime;

namespace Pure.Primitives.Materialized.Tests.DateTime;

using Date = Primitives.Date.Date;
using DateTime = Primitives.DateTime.DateTime;
using Time = Primitives.Time.Time;

public sealed record MaterializedDateTimeTests
{
    [Fact]
    public void MaterializeCorrectly()
    {
        IRandomizerDateTime dateTimeRandomizer = new RandomizerDateTime(
            new FieldOptionsDateTime()
        );

        IReadOnlyCollection<System.DateTime> randomDateTimes =
        [
            .. Enumerable
                .Range(0, 1000)
                .Select(_ =>
                    System.DateTime.Parse(
                        dateTimeRandomizer.Generate()!.Value.ToString("G")
                    )
                ),
        ];

        Assert.Equal(
            randomDateTimes,
            randomDateTimes.Select(x =>
                new MaterializedDateTime(
                    new DateTime(
                        new Date(DateOnly.FromDateTime(x)),
                        new Time(TimeOnly.FromDateTime(x))
                    )
                ).Value
            )
        );
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(99, 0)]
    [InlineData(100, 1)]
    [InlineData(123, 1)]
    [InlineData(789, 7)]
    [InlineData(999, 9)]
    public void RoundNanosecondDownToTicks(int nanosecond, int expectedTicks)
    {
        Assert.Equal(
            new System.DateTime(2026, 12, 18, 10, 30, 15, 500, 123).Add(
                TimeSpan.FromTicks(expectedTicks)
            ),
            new MaterializedDateTime(
                new UnvalidatedDateTime
                {
                    Day = new UShort(18),
                    Month = new UShort(12),
                    Year = new UShort(2026),
                    Hour = new UShort(10),
                    Minute = new UShort(30),
                    Second = new UShort(15),
                    Millisecond = new UShort(500),
                    Microsecond = new UShort(123),
                    Nanosecond = new UShort((ushort)nanosecond),
                }
            ).Value
        );
    }

    [Fact]
    public void NotOverflowOnLastNanosecond()
    {
        Assert.Equal(
            System.DateTime.MaxValue,
            new MaterializedDateTime(
                new UnvalidatedDateTime
                {
                    Day = new UShort(31),
                    Month = new UShort(12),
                    Year = new UShort(9999),
                    Hour = new UShort(23),
                    Minute = new UShort(59),
                    Second = new UShort(59),
                    Millisecond = new UShort(999),
                    Microsecond = new UShort(999),
                    Nanosecond = new UShort(999),
                }
            ).Value
        );
    }

    [Theory]
    [InlineData(1000)]
    [InlineData(1001)]
    [InlineData(ushort.MaxValue)]
    public void ThrowExceptionOnInvalidNanosecond(int nanosecond)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() =>
            new MaterializedDateTime(
                new UnvalidatedDateTime { Nanosecond = new UShort((ushort)nanosecond) }
            ).Value
        );

        Assert.Equal("Nanosecond is out of range.", exception.Message);
    }

    [Fact]
    public void ThrowExceptionOnInvalidHour()
    {
        _ = Assert.ThrowsAny<ArgumentException>(() =>
            new MaterializedDateTime(
                new UnvalidatedDateTime { Hour = new UShort(24) }
            ).Value
        );
    }

    [Fact]
    public void ThrowExceptionOnInvalidMinute()
    {
        _ = Assert.ThrowsAny<ArgumentException>(() =>
            new MaterializedDateTime(
                new UnvalidatedDateTime { Minute = new UShort(60) }
            ).Value
        );
    }

    [Fact]
    public void ThrowExceptionOnInvalidSecond()
    {
        _ = Assert.ThrowsAny<ArgumentException>(() =>
            new MaterializedDateTime(
                new UnvalidatedDateTime { Second = new UShort(60) }
            ).Value
        );
    }

    [Fact]
    public void ThrowExceptionOnInvalidMillisecond()
    {
        _ = Assert.ThrowsAny<ArgumentException>(() =>
            new MaterializedDateTime(
                new UnvalidatedDateTime { Millisecond = new UShort(1000) }
            ).Value
        );
    }

    [Fact]
    public void ThrowExceptionOnInvalidMicrosecond()
    {
        _ = Assert.ThrowsAny<ArgumentException>(() =>
            new MaterializedDateTime(
                new UnvalidatedDateTime { Microsecond = new UShort(1500) }
            ).Value
        );
    }

    [Fact]
    public void EvaluateOnEachValueReadOnly()
    {
        CountingNumber<ushort>[] components =
        [
            .. Enumerable.Range(0, 9).Select(_ => new CountingNumber<ushort>(1)),
        ];
        MaterializedDateTime materialized = new MaterializedDateTime(
            new UnvalidatedDateTime
            {
                Day = components[0],
                Month = components[1],
                Year = components[2],
                Hour = components[3],
                Minute = components[4],
                Second = components[5],
                Millisecond = components[6],
                Microsecond = components[7],
                Nanosecond = components[8],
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
            new MaterializedDateTime(new CurrentDateTime()).Equals(
                new MaterializedDateTime(new CurrentDateTime())
            )
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedDateTime(new CurrentDateTime()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedDateTime(new CurrentDateTime()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedDateTime(new CurrentDateTime()).ToString()
        );
    }
}
