public class BankAccount
{
    private static readonly List<BankAccount> _accounts = new();

    public int Id { get; }
    public float Balance { get; private set; }
    public bool IsActive { get; private set; } = true;

    public BankAccount(int id, float initialBalance)
    {
        Id = id;
        Balance = initialBalance;
        _accounts.Add(this);
    }

    public void Deposit(float amount)
    {
        Balance += amount;
    }

    public void Withdraw(float amount)
    {
        if (amount > Balance)
            throw new InvalidOperationException("Недостаточно средств на счёте");
        Balance -= amount;
    }

    public static BankAccount? FindAccount(int id)
    {
        return _accounts.FirstOrDefault(a => a.Id == id);
    }
}
