namespace AtmSimulation;

public class BankAccount : IAccount
{
    public string Owner { get; set; }
    public double Balance { get; protected set; }
    protected List<string> _transactionHistory;

    public BankAccount(string owner, double initialBalance)
    {
        Owner = owner;
        Balance = initialBalance;
        _transactionHistory = new List<string>();
        _transactionHistory.Add($"Account opened for {Owner} with {Balance} TL");
    }

    public bool Deposit(double amount)
    {
        if (amount <= 0) return false;

        Balance += amount;
        _transactionHistory.Add($"Deposited: +{amount} TL | New Balance: {Balance} TL");
        return true;
    }

    public virtual string Withdraw(double amount)
    {
        if (amount <= 0) return "Invalid amount!";
        if (amount > Balance) return "Insufficient balance!";

        Balance -= amount;
        _transactionHistory.Add($"Withdrew: -{amount} TL | New Balance: {Balance} TL");
        return "Success";
    }

    public void PrintHistory()
    {
        Console.WriteLine($"\n--- Transaction History for {Owner} ---");
        foreach (var item in _transactionHistory)
        {
            Console.WriteLine(item);
        }
    }
}
