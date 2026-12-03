namespace AtmSimulation;

public class SavingsAccount : BankAccount
{
    public double InterestRate { get; set; }

    public SavingsAccount(string owner, double initialBalance, double interestRate) 
        : base(owner, initialBalance)
    {
        InterestRate = interestRate;
    }

    public void ApplyInterest()
    {
        double interest = Balance * InterestRate;
        Balance += interest;
        _transactionHistory.Add($"Interest applied (+{InterestRate * 100}%): +{interest} TL | New Balance: {Balance} TL");
    }

    public override string Withdraw(double amount)
    {
        double fee = amount * 0.02;
        double totalAmount = amount + fee;

        if (amount <= 0) return "Invalid amount!";
        if (totalAmount > Balance) return $"Insufficient balance! (Total needed with 2% fee: {totalAmount} TL)";

        Balance -= totalAmount;
        _transactionHistory.Add($"Withdrew: -{amount} TL (Fee: {fee} TL) | New Balance: {Balance} TL");
        return "Success";
    }
}
