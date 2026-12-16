using System;
using MoneyApp;
#if MSTEST
using Microsoft.VisualStudio.TestTools.UnitTesting;
#endif

#if MSTEST
[TestClass]
#endif
public class MoneyTests
{
    static bool Throws<T>(Action action) where T : Exception
    {
        try { action(); } catch (T) { return true; }
        return false;
    }

    // 400 UAH за курсом 40 → 10 USD.
#if MSTEST
    [TestMethod]
#endif
    public void InDollars_Hryvnia_Converts()
    {
        // Arrange
        var m = new Money(400, "UAH", 40);
        // Act
        var actual = m.InDollars();
        // Assert
        if (!object.Equals(actual, 10m)) throw new Exception("Unexpected result");
    }

    // 0 USD → 0.
#if MSTEST
    [TestMethod]
#endif
    public void InDollars_Zero_ReturnsZero()
    {
        // Arrange
        var m = new Money();
        // Act
        var actual = m.InDollars();
        // Assert
        if (!object.Equals(actual, 0m)) throw new Exception("Unexpected result");
    }

    // 2 USD менше за 120 UAH за курсом 40.
#if MSTEST
    [TestMethod]
#endif
    public void Compare_Lower_ReturnsNegative()
    {
        // Arrange
        var m = new Money(2,"USD",1);
        // Act
        var actual = m.Compare(new Money(120,"UAH",40)) < 0;
        // Assert
        if (!object.Equals(actual, true)) throw new Exception("Unexpected result");
    }

    // 5 USD більше за 4 USD.
#if MSTEST
    [TestMethod]
#endif
    public void Compare_Greater_ReturnsPositive()
    {
        // Arrange
        var m = new Money(5,"USD",1);
        // Act
        var actual = m.Compare(new Money(4,"USD",1)) > 0;
        // Assert
        if (!object.Equals(actual, true)) throw new Exception("Unexpected result");
    }

    // 80 UAH за курсом 40 дорівнюють 2 USD.
#if MSTEST
    [TestMethod]
#endif
    public void Compare_Equivalent_ReturnsZero()
    {
        // Arrange
        var m = new Money(80,"UAH",40);
        // Act
        var actual = m.Compare(new Money(2,"USD",1));
        // Assert
        if (!object.Equals(actual, 0)) throw new Exception("Unexpected result");
    }

    // 400 UAH + 5 USD → 600 UAH за курсом 40.
#if MSTEST
    [TestMethod]
#endif
    public void Add_DifferentCurrencies_Converts()
    {
        // Arrange
        var m = new Money(400,"UAH",40);
        // Act
        var actual = m.Add(new Money(5,"USD",1)).ToString();
        // Assert
        if (!object.Equals(actual, "600.00 UAH")) throw new Exception("Unexpected result");
    }

    // 3 USD + 4 USD → 7 USD.
#if MSTEST
    [TestMethod]
#endif
    public void Add_SameCurrency_Sums()
    {
        // Arrange
        var m = new Money(3,"USD",1);
        // Act
        var actual = m.Add(new Money(4,"USD",1)).Amount;
        // Assert
        if (!object.Equals(actual, 7m)) throw new Exception("Unexpected result");
    }

    // Копія 3 USD дорівнює оригіналу.
#if MSTEST
    [TestMethod]
#endif
    public void Equals_Copy_ReturnsTrue()
    {
        // Arrange
        var m = new Money(3,"USD",1);
        // Act
        var actual = m.Equals(new Money(m));
        // Assert
        if (!object.Equals(actual, true)) throw new Exception("Unexpected result");
    }

    // Порівняння зі строкою дає false.
#if MSTEST
    [TestMethod]
#endif
    public void Equals_OtherType_ReturnsFalse()
    {
        // Arrange
        var m = new Money();
        // Act
        var actual = m.Equals("USD");
        // Assert
        if (!object.Equals(actual, false)) throw new Exception("Unexpected result");
    }

    // 3,5 EUR виводиться як 3.50 EUR.
#if MSTEST
    [TestMethod]
#endif
    public void ToString_Fraction_Formats()
    {
        // Arrange
        var m = new Money(3.5m,"eur",0.9m);
        // Act
        var actual = m.ToString();
        // Assert
        if (!object.Equals(actual, "3.50 EUR")) throw new Exception("Unexpected result");
    }

    // Еквівалентні суми мають однаковий хеш.
#if MSTEST
    [TestMethod]
#endif
    public void Hash_EquivalentValues_Matches()
    {
        // Arrange
        var m = new Money(40,"UAH",40);
        // Act
        var actual = m.GetHashCode() == new Money(1,"USD",1).GetHashCode();
        // Assert
        if (!object.Equals(actual, true)) throw new Exception("Unexpected result");
    }

    // Додавання null викликає ArgumentNullException.
#if MSTEST
    [TestMethod]
#endif
    public void Add_Null_Throws()
    {
        // Arrange
        var m = new Money();
        // Act
        var actual = Throws<ArgumentNullException>(() => m.Add(null));
        // Assert
        if (!object.Equals(actual, true)) throw new Exception("Unexpected result");
    }

    // Порівняння з null викликає ArgumentNullException.
#if MSTEST
    [TestMethod]
#endif
    public void Compare_Null_Throws()
    {
        // Arrange
        var m = new Money();
        // Act
        var actual = Throws<ArgumentNullException>(() => m.Compare(null));
        // Assert
        if (!object.Equals(actual, true)) throw new Exception("Unexpected result");
    }
}
