namespace main_task8;

public class TrustAccount : SavingsAccount
{
    private const double Bonus = 50.0;
    private const double MaxWithdrawPercent = 0.20;
    private const int MaxWithdrawals = 3;
    private int withdrawalCount = 0;

    public TrustAccount(string name = "Unnamed Account", double balance = 0.0, double interestRate = 3.0)
        : base(name, balance, interestRate)
    {
    }

    public override bool Deposit(double amount)
    {
        if (amount >= 5000)
            base.Deposit(Bonus);

        return base.Deposit(amount);
    }

    public override bool Withdraw(double amount)
    {
        if (withdrawalCount >= MaxWithdrawals)
            return false;

        if (amount > Balance * MaxWithdrawPercent)
            return false;

        withdrawalCount++;
        return base.Withdraw(amount);
    }

    public override string ToString()
    {
        return $"[Trust Account: {Name}: {Balance} - {InterestRate}%]";
    }
}
