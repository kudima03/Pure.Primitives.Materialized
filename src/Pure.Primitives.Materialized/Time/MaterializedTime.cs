using Pure.Primitives.Abstractions.Time;

namespace Pure.Primitives.Materialized.Time;

public sealed record MaterializedTime
{
    private readonly ITime _value;

    public MaterializedTime(ITime value)
    {
        _value = value;
    }

    public TimeOnly Value =>
        new TimeOnly(
            _value.Hour.NumberValue,
            _value.Minute.NumberValue,
            _value.Second.NumberValue,
            _value.Millisecond.NumberValue,
            _value.Microsecond.NumberValue
        ).Add(
            _value.Nanosecond.NumberValue switch
            {
                < 1000 and ushort nanosecond => TimeSpan.FromTicks(
                    nanosecond / TimeSpan.NanosecondsPerTick
                ),
                _ => throw new ArgumentException(
                    $"{nameof(ITime.Nanosecond)} is out of range."
                ),
            }
        );

    public bool Equals(MaterializedTime? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }
}
