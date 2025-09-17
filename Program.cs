using Sprint_1_Activity_3.Class;

Student student = new Student();
Bank bank = new Bank();
Store store = new Store();
Library library = new Library();

int option = 0;
    do
    {
        Console.Clear();
        Console.WriteLine("===== MENU Activity 3 =====");
        Console.WriteLine("1. Student ");
        Console.WriteLine("2. Bank Disposit ");
        Console.WriteLine("3. Store ");
        Console.WriteLine("4. Library ");
        Console.WriteLine("0. Exit");
        Console.Write("CHOOSE AN OPTION: ");

            
        if (!int.TryParse(Console.ReadLine(), out option))
        {
            Console.WriteLine("Invalid option, press a key to continue...");
            Console.ReadKey();
            continue; 
        }

        switch (option)
        {
            case 1:
                optionStudent(student);
                break;

            case 2:
                optionBank(bank);
                break;

            case 3:
                optionStore(store);
                break;
            
            case 4:
                optionLibrery(library);
                break;
    
            case 0:
                Console.WriteLine("Exiting to the main menu...");
                break;

            default:
                Console.WriteLine("Invalid option, try again.");
                break;
        }

        if (option != 0)
        {
            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey();
        }

    } while (option != 0);
        


static void optionStudent(Student student)
{
    int option = 0;
    do
    {
        Console.Clear();
        Console.WriteLine("===== MENU STUDENT =====");
        Console.WriteLine("1. Save student ");
        Console.WriteLine("2. View student ");
        Console.WriteLine("0. Exit");
        Console.Write("CHOOSE AN OPTION: ");

            
        if (!int.TryParse(Console.ReadLine(), out option))
        {
            Console.WriteLine("Invalid option, press a key to continue...");
            Console.ReadKey();
            continue; 
        }

        switch (option)
        {
            case 1:
                
                Console.WriteLine("Enter student name: ");
                string studentName = Console.ReadLine();
                
                Console.WriteLine("Enter student age: ");
                int studentAge = int.Parse(Console.ReadLine());
                
                Console.WriteLine("Enter student grade: ");
                int studentGrade = int.Parse(Console.ReadLine());
                
                student.StudentAdd(studentName, studentAge, studentGrade);
                break;

            case 2:
                Console.WriteLine("Enter the name of the student you want to search for: ");
                studentName = Console.ReadLine();
                
                student.StudentView(studentName);
                break;
            
            case 0:
                Console.WriteLine("Exiting to the main menu...");
                break;

            default:
                Console.WriteLine("Invalid option, try again.");
                break;
        }

        if (option != 0)
        {
            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey();
        }

    } while (option != 0);
        
}

static void optionBank(Bank bank)
{
    int option = 0;
    do
    {
        Console.Clear();
        Console.WriteLine("===== MENU BANK =====");
        Console.WriteLine("1. Save Account ");
        Console.WriteLine("2. Check Balance ");
        Console.WriteLine("3. Deposit Money ");
        Console.WriteLine("0. Exit");
        Console.Write("CHOOSE AN OPTION: ");
        
        if (!int.TryParse(Console.ReadLine(), out option))
        {
            Console.WriteLine("Invalid option, press a key to continue...");
            Console.ReadKey();
            continue; 
        }

        switch (option)
        {
            case 1:
                
                Console.WriteLine("Enter Number Account: ");
                int inputAccount = int.Parse(Console.ReadLine());
                
                Console.WriteLine("Enter Owner Name : ");
                string ownerName = Console.ReadLine();
                
                Console.WriteLine("Enter Balance : ");
                double balance = double.Parse(Console.ReadLine());
                
                bank.BankAdd(inputAccount, ownerName, balance);
                break;

            case 2:
                Console.WriteLine("Enter the number of the account you want to search for: ");
                inputAccount = int.Parse(Console.ReadLine());
                
                bank.BankView(inputAccount);
                break;

            case 3:
                Console.WriteLine("Enter the account number to deposit: ");
                inputAccount = int.Parse(Console.ReadLine());
                
                Console.WriteLine("Enter the amount to deposit : ");
                double deposit = double.Parse(Console.ReadLine());
                
                bank.BankDisposit(inputAccount, deposit);
                break;
    
            case 0:
                Console.WriteLine("Exiting to the main menu...");
                break;

            default:
                Console.WriteLine("Invalid option, try again.");
                break;
        }

        if (option != 0)
        {
            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey();
        }

    } while (option != 0);
        
}

static void optionStore(Store store)
{
    int option = 0;
    do
    {
        Console.Clear();
        Console.WriteLine("===== MENU STORE =====");
        Console.WriteLine("1. Save Product ");
        Console.WriteLine("2. Check Details of Product ");
        Console.WriteLine("3. Sell Product ");
        Console.WriteLine("0. Exit");
        Console.Write("CHOOSE AN OPTION: ");
        
        if (!int.TryParse(Console.ReadLine(), out option))
        {
            Console.WriteLine("Invalid option, press a key to continue...");
            Console.ReadKey();
            continue; 
        }

        switch (option)
        {
            case 1:
                
                Console.WriteLine("Enter Name Product: ");
                string inputName = Console.ReadLine();
                
                Console.WriteLine("Enter Price of Product : ");
                double price = double.Parse(Console.ReadLine());
                
                Console.WriteLine("Enter Amount of Product : ");
                int amount = int.Parse(Console.ReadLine());
                
                store.AddStore(inputName, price, amount);
                break;

            case 2:
                Console.WriteLine("Enter the name of the product you want to search for: ");
                inputName = Console.ReadLine();
                
                store.Details(inputName);
                break;

            case 3:
                Console.WriteLine("Enter the product to sell: ");
                inputName = Console.ReadLine();
                
                Console.WriteLine("Enter the amount of product : ");
                amount = int.Parse(Console.ReadLine());
                
                store.sellProduct(inputName,amount);
                break;
    
            case 0:
                Console.WriteLine("Exiting to the main menu...");
                break;

            default:
                Console.WriteLine("Invalid option, try again.");
                break;
        }

        if (option != 0)
        {
            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey();
        }

    } while (option != 0);
        
}

static void optionLibrery(Library library)
{
    int option = 0;
    do
    {
        Console.Clear();
        Console.WriteLine("===== MENU LIBRARY =====");
        Console.WriteLine("1. Save Book ");
        Console.WriteLine("2. Check Details of a book ");
        Console.WriteLine("0. Exit");
        Console.Write("CHOOSE AN OPTION: ");
        
        if (!int.TryParse(Console.ReadLine(), out option))
        {
            Console.WriteLine("Invalid option, press a key to continue...");
            Console.ReadKey();
            continue; 
        }

        switch (option)
        {
            case 1:
                
                Console.WriteLine("Enter Title of Book: ");
                string inputName = Console.ReadLine();
                
                Console.WriteLine("Enter Author Name: ");
                string inputAuthor = Console.ReadLine();
                
                Console.WriteLine("Enter Amount of Product: ");
                int inputPages = int.Parse(Console.ReadLine());
                
                library.AddBook(inputName, inputAuthor, inputPages);
                break;

            case 2:
                Console.WriteLine("Enter the name of the book you want to search for: ");
                inputName = Console.ReadLine();
                
                library.PrintBooks(inputName);
                break;
            
            case 0:
                Console.WriteLine("Exiting to the main menu...");
                break;

            default:
                Console.WriteLine("Invalid option, try again.");
                break;
        }

        if (option != 0)
        {
            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey();
        }

    } while (option != 0);
        
}
    