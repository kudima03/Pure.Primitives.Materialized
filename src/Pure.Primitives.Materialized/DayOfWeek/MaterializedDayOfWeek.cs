using Pure.Primitives.Abstractions.DayOfWeek;

namespace Pure.Primitives.Materialized.DayOfWeek;

public sealed record MaterializedDayOfWeek
{
    private readonly IDayOfWeek _value;

    public MaterializedDayOfWeek(IDayOfWeek value)
    {
        _value = value;
    }

    public System.DayOfWeek Value =>
        _value.DayNumberValue.NumberValue switch
        {
            1 => System.DayOfWeek.Monday,
            2 => System.DayOfWeek.Tuesday,
            3 => System.DayOfWeek.Wednesday,
            4 => System.DayOfWeek.Thursday,
            5 => System.DayOfWeek.Friday,
            6 => System.DayOfWeek.Saturday,
            7 => System.DayOfWeek.Sunday,
            _ => throw new ArgumentException(
                $"{nameof(IDayOfWeek.DayNumberValue)} is out of range."
            ),
        };

    public bool Equals(MaterializedDayOfWeek? other)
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
