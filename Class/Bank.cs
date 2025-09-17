namespace Sprint_1_Activity_3.Class;

public class Bank
{
    public int Id { get; set; }
    public int Account { get; set; }
    
    public string Name { get; set; }
    
    public double Balance { get; set; }
    
    public List<Bank> Savings = new List<Bank>();

    public void BankAdd(int account, string name, double balance)
    {
        int nextId = Id + 1;
        Savings.Add(new Bank { Id = nextId, Account = account, Name = name, Balance = balance });
        Console.WriteLine($"Account {account} has been added to {name}.");
    }

    public void BankView(int account)
    {
        if (Savings.Count == 0)
        {
            Console.WriteLine("there are no saved accounts.");
        }
        
        Bank bank = null;
        
        foreach (Bank b in Savings)
        {
            if (b.Account == account || b.Id == account)
            {
                Console.WriteLine($"the balance of account {b.Account} is {b.Balance}.");
            }
            else
            {
                Console.WriteLine($"Account not found.");
            }
        }
        
    }

    public void BankDisposit(int account, double newBalance)
    {
        if (Savings.Count == 0)
        {
            Console.WriteLine("there are no saved accounts.");
        }
        
        Bank bank = null;
        
        foreach (Bank b in Savings)
        {
            if (b.Account == account || b.Id == account)
            {
                b.Balance += newBalance;
                Console.WriteLine($"balance updated successfully");
            }
            else
            {
                Console.WriteLine($"Account not found.");
            }
        }
    }
}