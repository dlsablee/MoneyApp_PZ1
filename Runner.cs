using System;
using System.Reflection;

class Runner
{
    static int Main()
    {
        int failed = 0;
        foreach (var method in typeof(MoneyTests).GetMethods(
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            try
            {
                method.Invoke(new MoneyTests(), null);
                Console.WriteLine("PASS " + method.Name);
            }
            catch (TargetInvocationException ex)
            {
                failed++;
                Console.WriteLine("FAIL " + method.Name + " " + ex.InnerException.GetType().Name);
            }
        }
        Console.WriteLine("Failures: " + failed);
        return failed == 0 ? 0 : 1;
    }
}
