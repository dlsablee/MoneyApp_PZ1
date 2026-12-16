namespace MoneyApp
{
    public interface IMoney
    {
        decimal InDollars();
        int Compare(Money other);
        Money Add(Money other);
    }
}
