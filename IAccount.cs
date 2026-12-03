namespace AtmSimulation;

public interface IAccount
{
    string Owner { get; }
    double Balance { get; }
    bool Deposit(double amount);
    string Withdraw(double amount);
    void PrintHistory();
}
