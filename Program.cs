double balance = 1000.0;
List<string> transactionHistory = new List<string>();
transactionHistory.Add($"Account opened with initial balance: {balance} TL");

while (true)
{
    Console.WriteLine("\n=== MINI ATM ===");
    Console.WriteLine("1. View Balance");
    Console.WriteLine("2. Deposit Money");
    Console.WriteLine("3. Withdraw Money");
    Console.WriteLine("4. Transaction History");
    Console.WriteLine("5. Exit");
    Console.Write("Select an option (1-5): ");

    string input = (Console.ReadLine() ?? "").Trim();

    if (input == "1")
    {
        Console.WriteLine($"Current balance: {balance} TL");
    }
    else if (input == "2")
    {
        Console.Write("Enter amount to deposit: ");
        if (double.TryParse(Console.ReadLine(), out double depositAmount) && depositAmount > 0)
        {
            balance += depositAmount;
            transactionHistory.Add($"Deposited: +{depositAmount} TL | New Balance: {balance} TL");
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
        if (double.TryParse(Console.ReadLine(), out double withdrawAmount) && withdrawAmount > 0)
        {
            if (withdrawAmount <= balance)
            {
                balance -= withdrawAmount;
                transactionHistory.Add($"Withdrew: -{withdrawAmount} TL | New Balance: {balance} TL");
                Console.WriteLine("Withdrawal successful!");
            }
            else
            {
                Console.WriteLine("Insufficient balance!");
            }
        }
        else
        {
            Console.WriteLine("Invalid amount!");
        }
    }
    else if (input == "4")
    {
        Console.WriteLine("\n--- Transaction History ---");
        foreach (string item in transactionHistory)
        {
            Console.WriteLine(item);
        }
    }
    else if (input == "5")
    {
        Console.WriteLine("Thank you for using Mini ATM. Goodbye!");
        break;
    }
    else
    {
        Console.WriteLine("Invalid selection. Please enter a number between 1 and 5.");
    }
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();

}
