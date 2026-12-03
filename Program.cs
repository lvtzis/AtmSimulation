using AtmSimulation;

Console.Write("Enter your name: ");
string ownerName = (Console.ReadLine() ?? "User").Trim();

Console.WriteLine("Select Account Type:");
Console.WriteLine("1. Standard Checking Account");
Console.WriteLine("2. Savings Account (10% Interest, 2% Withdrawal Fee)");
Console.Write("Choice (1-2): ");
string accountChoice = (Console.ReadLine() ?? "1").Trim();

IAccount account;

if (accountChoice == "2")
{
    account = new SavingsAccount(ownerName, 1000.0, 0.10);
}
else
{
    account = new BankAccount(ownerName, 1000.0);
}

while (true)
{
    Console.WriteLine($"\n=== DGPAYS MINI ATM ({account.Owner}) ===");
    Console.WriteLine("1. View Balance");
    Console.WriteLine("2. Deposit Money");
    Console.WriteLine("3. Withdraw Money");
    Console.WriteLine("4. Transaction History");
    if (account is SavingsAccount)
    {
        Console.WriteLine("5. Apply Interest");
        Console.WriteLine("6. Exit");
    }
    else
    {
        Console.WriteLine("5. Exit");
    }

    Console.Write("Select an option: ");
    string input = (Console.ReadLine() ?? "").Trim();

    if (input == "1")
    {
        Console.WriteLine($"Current balance: {account.Balance} TL");
    }
    else if (input == "2")
    {
        Console.Write("Enter amount to deposit: ");
        if (double.TryParse(Console.ReadLine(), out double amount) && account.Deposit(amount))
        {
            Console.WriteLine("Deposit successful!");
        }
        else
        {
            Console.WriteLine("Invalid amount!");
        }
    }
    else if (input == "3")
    {
        Console.Write("Enter amount to withdraw: ");
        if (double.TryParse(Console.ReadLine(), out double amount))
        {
            string result = account.Withdraw(amount);
            Console.WriteLine(result == "Success" ? "Withdrawal successful!" : result);
        }
        else
        {
            Console.WriteLine("Invalid amount!");
        }
    }
    else if (input == "4")
    {
        account.PrintHistory();
    }
    else if (input == "5" && account is SavingsAccount savingsAccount)
    {
        savingsAccount.ApplyInterest();
        Console.WriteLine("Interest applied successfully!");
    }
    else if ((input == "5" && account is not SavingsAccount) || (input == "6" && account is SavingsAccount))
    {
        Console.WriteLine("Goodbye!");
        break;
    }
    else
    {
        Console.WriteLine("Invalid option!");
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}
