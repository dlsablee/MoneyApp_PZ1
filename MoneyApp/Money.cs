using System;
using System.Globalization;

namespace MoneyApp
{
    public sealed class Money : IMoney
    {
        public decimal Amount { get; private set; }
        public string Currency { get; private set; }
        // Кількість одиниць цієї валюти за один долар.
        public decimal Rate { get; private set; }

        public Money() : this(0m, "USD", 1m) { }
        public Money(Money source) : this(source.Amount, source.Currency, source.Rate) { }
        public Money(decimal amount, string currency, decimal rate)
        {
            if (rate <= 0) throw new ArgumentOutOfRangeException("rate");
            if (string.IsNullOrWhiteSpace(currency)) throw new ArgumentException("currency");
            Amount = amount;
            Currency = currency.Trim().ToUpperInvariant();
            Rate = rate;
        }

        public decimal InDollars()
        {
            return Amount / Rate;
        }

        public int Compare(Money other)
        {
            if (other == null) throw new ArgumentNullException("other");
            return InDollars().CompareTo(other.InDollars());
        }

        public Money Add(Money other)
        {
            if (other == null) throw new ArgumentNullException("other");
            decimal converted = other.Rate == Rate ? other.Amount : other.InDollars() * Rate;
            return new Money(Amount + converted, Currency, Rate);
        }

        public override bool Equals(object obj)
        {
            Money other = obj as Money;
            return other != null && Compare(other) == 0;
        }

        public override int GetHashCode()
        {
            return InDollars().GetHashCode();
        }

        public override string ToString()
        {
            return Amount.ToString("0.00", CultureInfo.InvariantCulture) + " " + Currency;
        }
    }
}
