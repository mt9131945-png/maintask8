namespace main_task8;

public class SavingsAccount : Account
{
    public double InterestRate { get; set; }

    public SavingsAccount(string name = "Unnamed Account", double balance = 0.0, double interestRate = 3.0)
        : base(name, balance)
    {
        InterestRate = interestRate;
    }

    public override bool Deposit(double amount)
    {
        return base.Deposit(amount + (amount * InterestRate / 100));
    }

    public override string ToString()
    {
        return $"[Savings Account: {Name}: {Balance} - {InterestRate}%]";
    }
}

