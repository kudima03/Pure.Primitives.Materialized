using Pure.Primitives.Number;
using Pure.Primitives.Time;
using MaterializedTime = Pure.Primitives.Materialized.Time.MaterializedTime;

namespace Pure.Primitives.Materialized.Tests.Time;

using Time = Primitives.Time.Time;

public sealed record MaterializedTimeTests
{
    [Fact]
    public void MaterializeCorrectly()
    {
        Random random = new Random();
        TimeOnly time = new TimeOnly(
            random.Next(23),
            random.Next(59),
            random.Next(59),
            random.Next(999),
            random.Next(999)
        );
        IReadOnlyCollection<TimeOnly> randomTimes =
        [
            .. Enumerable
                .Range(0, 1000)
                .Select(_ => time.AddHours(random.Next(100)).AddMinutes(random.Next())),
        ];
        Assert.Equal(
            randomTimes,
            randomTimes.Select(x => new MaterializedTime(new Time(x)).Value)
        );
    }

    [Fact]
    public void MaterializeTicksCorrectly()
    {
        Random random = new Random();
        IReadOnlyCollection<TimeOnly> randomTimes =
        [
            .. Enumerable
                .Range(0, 1000)
                .Select(_ => new TimeOnly(random.NextInt64(TimeSpan.TicksPerDay))),
        ];
        Assert.Equal(
            randomTimes,
            randomTimes.Select(x => new MaterializedTime(new Time(x)).Value)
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
            new TimeOnly(10, 30, 15, 500, 123).Add(TimeSpan.FromTicks(expectedTicks)),
            new MaterializedTime(
                new UnvalidatedDateTime
                {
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
            TimeOnly.MaxValue,
            new MaterializedTime(
                new UnvalidatedDateTime
                {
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
            new MaterializedTime(
                new UnvalidatedDateTime { Nanosecond = new UShort((ushort)nanosecond) }
            ).Value
        );

        Assert.Equal("Nanosecond is out of range.", exception.Message);
    }

    [Fact]
    public void ThrowExceptionOnInvalidHour()
    {
        _ = Assert.ThrowsAny<ArgumentException>(() =>
            new MaterializedTime(new UnvalidatedDateTime { Hour = new UShort(24) }).Value
        );
    }

    [Fact]
    public void ThrowExceptionOnInvalidMinute()
    {
        _ = Assert.ThrowsAny<ArgumentException>(() =>
            new MaterializedTime(
                new UnvalidatedDateTime { Minute = new UShort(60) }
            ).Value
        );
    }

    [Fact]
    public void ThrowExceptionOnInvalidSecond()
    {
        _ = Assert.ThrowsAny<ArgumentException>(() =>
            new MaterializedTime(
                new UnvalidatedDateTime { Second = new UShort(60) }
            ).Value
        );
    }

    [Fact]
    public void ThrowExceptionOnInvalidMillisecond()
    {
        _ = Assert.ThrowsAny<ArgumentException>(() =>
            new MaterializedTime(
                new UnvalidatedDateTime { Millisecond = new UShort(1000) }
            ).Value
        );
    }

    [Fact]
    public void ThrowExceptionOnInvalidMicrosecond()
    {
        _ = Assert.ThrowsAny<ArgumentException>(() =>
            new MaterializedTime(
                new UnvalidatedDateTime { Microsecond = new UShort(1500) }
            ).Value
        );
    }

    [Fact]
    public void EvaluateOnEachValueReadOnly()
    {
        CountingNumber<ushort>[] components =
        [
            .. Enumerable.Range(0, 6).Select(_ => new CountingNumber<ushort>(1)),
        ];
        MaterializedTime materialized = new MaterializedTime(
            new UnvalidatedDateTime
            {
                Hour = components[0],
                Minute = components[1],
                Second = components[2],
                Millisecond = components[3],
                Microsecond = components[4],
                Nanosecond = components[5],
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
            new MaterializedTime(new CurrentTime()).Equals(
                new MaterializedTime(new CurrentTime())
            )
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedTime(new CurrentTime()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedTime(new CurrentTime()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MaterializedTime(new CurrentTime()).ToString()
        );
    }
}
