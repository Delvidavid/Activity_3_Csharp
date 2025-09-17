namespace Sprint_1_Activity_3.Class;

public class Store
{ 
    public int Id {get; set;}
    public string Name {get; set;}
    public double Price {get; set;}
    public int Cant {get; set;}
    
    List<Store>  stores = new List<Store>();

    public void AddStore(string storeName, double storePrice, int storeCant)
    {
        
        if (stores.Exists(x => x.Name == storeName))
        {
            Console.WriteLine("Store already exists");
        }
        else
        {
            int nextId = Id + 1;
            stores.Add(new Store{Id = nextId, Name = storeName, Price = storePrice, Cant = storeCant});
            Console.WriteLine($"Added store {storeName}");
        }
        
    }

    public void Details(string storeName)
    {
        
        
        
        if (stores.Find(x => x.Name == storeName) == null)
        {
            Console.WriteLine($"Store {storeName} does not exist");
        }
        else
        {
            Console.WriteLine($"Found store {storeName}");
            foreach (var store in stores)
            {
                Console.WriteLine($"Price: {store.Price} --- Cant: {store.Cant}");
            }
        }
        
    }

    public void sellProduct(string storeName,int cant)
    {
        if (stores.Find(x => x.Name == storeName) == null)
        {
            throw new Exception("Store does not exist");
        }
        else 
        {
            foreach (var store in stores)
            {
                if (store.Cant < 0 || store.Cant < cant)
                {
                    Console.WriteLine($"Amount insufficient of {store.Name}");
                    Console.WriteLine($"Available amount: {store.Cant}");
                }
                else 
                { 
                    Console.WriteLine("Product sold");
                    Console.WriteLine($"Price Unitary: {store.Price}");
                    Console.WriteLine($"Amount: {cant}");
                    double result = store.Price * cant;
                    Console.WriteLine($"Total Price: {result}");
                    
                    store.Cant -= cant; 
                }
            }
        }
    }
    
}