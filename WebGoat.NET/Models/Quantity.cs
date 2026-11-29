using System;

namespace WebGoatCore.Models
{
    public sealed class Quantity
    {
        public const int Min = 1;
        public const int Max = 1000;

        public int Value { get; }

        public Quantity(int value)
        {
            if (value < Min || value > Max)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Quantity must be between 1 and 1000."
                );
            }

            Value = value;
        }

        public Quantity Add(Quantity quantity)
        {
            return new Quantity(
                checked(Value + quantity.Value)
            );
        }

        // Viser den numeriske værdi frem for klassens navn.
        public override string ToString()
        {
            return Value.ToString();
        }
    }
}