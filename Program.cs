namespace Lin_Q;

public class Program
{
    public class product()
    {
        public int code{ get; set; }
        public string name { get; set; }
        public double price { get; set; }
    }

    public class client()
    {
        public int id { get; set; }
        public string name { get; set; } 
        public int  age { get; set; }
        public List<product> products { get; set; }
    }
    
    public static void Main(string[] args)
    {
        var laptop = new product{code=1,name="Laptop",price=1200.00};
        var celular =  new product{code=2,name="Celular",price=900.00};
        var libro = new product{code=3,name="Libro",price=120.00};
        var audifonos = new product{code=4,name="Audifonos",price=45.00};

        var client1 = new client {id = 12391,
            name = "Carlito",
            age = 25,
            products = new List<product>{laptop,libro}};
        var client2 = new client {id = 41128, name = "MrTrans", age = 29, products = new List<product>{celular,audifonos,libro} };
        
        List<client> clients = new List<client>{client1, client2};

        foreach (var client in clients)
        {
            Console.WriteLine($"El cliente {client.name}." +
                              $"\nedad: {client.age}." +
                              $"\nproductos: {client.products.Count}");
            Console.WriteLine("---------------------------");
            foreach (var product in client.products)
            {
                Console.WriteLine($"-codigo: {product.code}" +
                                  $"\n-nombre: {product.name}" +
                                  $"\n-precio: {product.price}");
                Console.WriteLine("---------------------------");
            }
        }
    }
}