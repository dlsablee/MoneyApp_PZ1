using System;
namespace MoneyApp
{
    class Program
    {
        static void Main()
        {
            var wallet = new Money(400, "UAH", 40);
            Console.WriteLine(wallet.Add(new Money(5, "USD", 1)));
        }
    }
}
