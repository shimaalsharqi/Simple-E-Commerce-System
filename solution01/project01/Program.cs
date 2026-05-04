using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

class Product
{
    public int Id;
    public string Name;
    public double Price;
    public int Quantity;
}

class Program
{
    static List<Product> products = new List<Product>();
    static List<Product> cart = new List<Product>();

    static void Main()
    {
        LoadProducts();

        while (true)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. View Products");
            Console.WriteLine("3. Search Product");
            Console.WriteLine("4. Add To Cart");
            Console.WriteLine("5. View Cart");
            Console.WriteLine("6. Checkout");
            Console.WriteLine("7. Exit");

            try
            {
                Console.Write("Choose: ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1: AddProduct(); break;
                    case 2: ViewProducts(); break;
                    case 3: SearchMenu(); break;
                    case 4: AddToCartMenu(); break;
                    case 5: ViewCart(0); break;
                    case 6: Checkout(); break;
                    case 7:
                        SaveProducts();
                        return;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
            catch
            {
                Console.WriteLine("Invalid input!");
            }
        }
    }

    // ================= ADD PRODUCT =================
    static void AddProduct()
    {
        try
        {
            Product p = new Product();

            Console.Write("Id: ");
            p.Id = int.Parse(Console.ReadLine());

            Console.Write("Name: ");
            p.Name = Console.ReadLine();

            Console.Write("Price: ");
            p.Price = double.Parse(Console.ReadLine());

            Console.Write("Quantity: ");
            p.Quantity = int.Parse(Console.ReadLine());

            products.Add(p);

            Console.WriteLine("Product added!");
        }
        catch
        {
            Console.WriteLine("Invalid input while adding product!");
        }
    }

    // ================= VIEW PRODUCTS =================
    static void ViewProducts()
    {
        if (products.Count == 0)
        {
            Console.WriteLine("No products available.");
            return;
        }

        foreach (var p in products)
        {
            Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}, Qty: {p.Quantity}");
        }
    }

    // ================= SEARCH MENU =================
    static void SearchMenu()
    {
        Console.WriteLine("1. By ID");
        Console.WriteLine("2. By Name");

        int choice = int.Parse(Console.ReadLine());

        if (choice == 1)
        {
            Console.Write("Enter ID: ");
            int id = int.Parse(Console.ReadLine());

            Product found;
            if (TryFindProduct(id, out found))
                Console.WriteLine($"Found: {found.Name}");
            else
                Console.WriteLine("Not found");
        }
        else
        {
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Product p = SearchProduct(name);

            if (p != null)
                Console.WriteLine($"Found: {p.Name}");
            else
                Console.WriteLine("Not found");
        }
    }

    // ================= METHOD OVERLOADING =================
    static Product SearchProduct(int id)
    {
        return products.FirstOrDefault(p => p.Id == id);
    }

    static Product SearchProduct(string name)
    {
        return products.FirstOrDefault(p => p.Name == name);
    }

    // ================= OUT =================
    static bool TryFindProduct(int id, out Product found)
    {
        found = products.FirstOrDefault(p => p.Id == id);
        return found != null;
    }

    // ================= ADD TO CART =================
    static void AddToCartMenu()
    {
        try
        {
            Console.Write("Enter Product ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Quantity: ");
            int qty = int.Parse(Console.ReadLine());

            AddToCart(id, qty);
            Console.WriteLine("Added to cart!");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    static void AddToCart(int id, int qty)
    {
        Product p;

        if (!TryFindProduct(id, out p))
            throw new Exception("Product not found");

        if (p.Quantity < qty)
            throw new Exception("Not enough quantity");

        UpdateQuantity(ref p.Quantity, qty);

        cart.Add(new Product
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Quantity = qty
        });
    }

    // ================= REF =================
    static void UpdateQuantity(ref int quantity, int amount)
    {
        quantity -= amount;
    }

    // ================= RECURSION (VIEW CART) =================
    static void ViewCart(int index)
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("Cart is empty.");
            return;
        }

        if (index >= cart.Count)
            return;

        var item = cart[index];

        Console.WriteLine($"Name: {item.Name}, Qty: {item.Quantity}, Price: {item.Price}");

        ViewCart(index + 1);
    }

    // ================= CHECKOUT =================
    static void Checkout()
    {
        double total = 0;

        foreach (var item in cart)
        {
            total += item.Price * item.Quantity;
        }

        Console.WriteLine($"Total = {total}");
        cart.Clear();
    }

    // ================= FILE HANDLING =================
    static void SaveProducts()
    {
        using (StreamWriter sw = new StreamWriter("products.txt"))
        {
            foreach (var p in products)
            {
                sw.WriteLine($"{p.Id},{p.Name},{p.Price},{p.Quantity}");
            }
        }
    }

    static void LoadProducts()
    {
        if (!File.Exists("products.txt"))
            return;

        string[] lines = File.ReadAllLines("products.txt");

        foreach (var line in lines)
        {
            var parts = line.Split(',');

            products.Add(new Product
            {
                Id = int.Parse(parts[0]),
                Name = parts[1],
                Price = double.Parse(parts[2]),
                Quantity = int.Parse(parts[3])
            });
        }
    }
}