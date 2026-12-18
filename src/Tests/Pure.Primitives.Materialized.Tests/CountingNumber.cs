using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Materialized.Tests;

internal sealed record CountingNumber<T> : INumber<T>
    where T : System.Numerics.INumber<T>
{
    public CountingNumber(T value)
    {
        NumberValue = value;
    }

    public int Reads { get; private set; }

    public T NumberValue
    {
        get
        {
            Reads++;
            return field;
        }
    }
}
