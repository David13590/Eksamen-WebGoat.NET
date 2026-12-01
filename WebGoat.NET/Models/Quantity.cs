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
            // The add function fails if we provoke an integer overflow.
            // Added try-catch to handle that.
            // A more proper solution might be checking for overflow before performing the addition.
            // Thereby allowing the user to try again instead of crashing the application.
            // But this is good enough for now. 
            // --- DKF ---
            try
            {
                return new Quantity(
                    checked(Value + quantity.Value)
                );
            }
            catch (OverflowException)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(quantity),
                    "Resulting quantity is out of range."
                );
            }
        }

        // Viser den numeriske værdi frem for klassens navn.
        // Though this function has no explicit references, it has one implicit in OrderRepository.cs 
        public override string ToString()
        {
            return Value.ToString();
        }
    }
}