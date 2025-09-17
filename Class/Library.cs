namespace Sprint_1_Activity_3.Class;

public class Library
{
    private int Id;
    public string Name {get;set;}
    public string Author {get;set;}
    public int Pages  {get;set;}
    
    List<Library> books = new List<Library>();

    public void AddBook(string name, string author, int pages)
    {
        if (books.Exists(x => x.Name == Name))
        {
            throw new Exception("Store already exists");
        }
        else
        {
            int nextId = Id + 1;
            books.Add(new Library() { Id = nextId, Name = name, Author = author, Pages = pages });
            Console.WriteLine("Book added successfully");
        }
        
    }

    public void PrintBooks(string bookName)
    {
        if (books.Find(x => x.Name == bookName) == null)
        {
            Console.WriteLine($"Store {bookName} does not exist");
        }
        else
        {
            Console.WriteLine($"Found store {bookName}");
            foreach (var book in books)
            {
                Console.WriteLine($"Author: {book.Author}");
                if (book.Pages > 300)
                {
                    Console.WriteLine($"Book {book.Name} has more than 300 pages.");
                }
                else
                {
                    Console.WriteLine($"Book {book.Name} has less than 300 pages.");
                }
            }
        }
    }
    
}