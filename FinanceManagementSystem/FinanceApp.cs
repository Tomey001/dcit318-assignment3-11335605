using System;
using System.Collections.Generic;

public class FinanceApp
{
    private List<Transaction> _transactions = new();

    public void Run()
    {
        // i. Instantiate SavingsAccount
        SavingsAccount savingsAccount = new("ACC123456", 1000m);

        // ii. Create sample transactions
        Transaction t1 = new(1, DateTime.Now, 150m, "Groceries");
        Transaction t2 = new(2, DateTime.Now, 300m, "Utilities");
        Transaction t3 = new(3, DateTime.Now, 250m, "Entertainment");

        // iii. Process transactions
        ITransactionProcessor processor1 = new MobileMoneyProcessor();
        ITransactionProcessor processor2 = new BankTransferProcessor();
        ITransactionProcessor processor3 = new CryptoWalletProcessor();

        processor1.Process(t1);
        processor2.Process(t2);
        processor3.Process(t3);

        // iv. Apply transactions to the account
        savingsAccount.ApplyTransaction(t1);
        savingsAccount.ApplyTransaction(t2);
        savingsAccount.ApplyTransaction(t3);

        // v. Add to transaction list
        _transactions.Add(t1);
        _transactions.Add(t2);
        _transactions.Add(t3);
    }
}
