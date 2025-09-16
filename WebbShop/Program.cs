using Microsoft.VisualBasic;
using System.Diagnostics.CodeAnalysis;
using WebbShop.ProductData;

namespace WebbShop
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Product> inventory = new List<Product>()
            {
                new Book {Name = "Star wars", Brand = "Disney publishment", Price = 299.99, Author = "George Lucas"},
                new Electronics {Name = "Iphone", Brand = "Apple", Price = 12999.99, WarrantyYears = 3},
                new Clothing {Name = "T-shirt", Brand = "Monclear",Price = 699.99, Size = "L"},
            };


            bool running = true;
            while(running)
            {
                Console.WriteLine("=== Tamins WebShop Admin Panel ==");
                Console.WriteLine("[1]. Lägg till Produkt");
                Console.WriteLine("[2]. Lista produkter");
                Console.WriteLine("[3]. Antal produkter");
                Console.WriteLine("[4]. Totalt värde");
                Console.WriteLine("[5]. Ändra global rabatt");
                Console.WriteLine("[6]. Avsluta");
                Console.Write("Enter: ");

                int choice = int.Parse(Console.ReadLine());
                Console.Clear();
                switch (choice)
                {
                    case 1:
                        AddProductMenu(inventory);
                        Console.WriteLine();
                        break;

                    case 2:
                        ListProducts(inventory);
                        Console.WriteLine();
                        break;

                    case 3:
                        Console.Write("The total amount of products is: ");
                        Console.WriteLine(Product.TotalCount);
                        Console.WriteLine();
                        break;

                    case 4:
                        CalculateTotalValue(inventory);
                        Console.WriteLine();
                        break;

                    case 5:
                        ChangeGlobalDiscount();
                        Console.WriteLine("The discount is now added to all the products");
                        break;

                    case 6:
                        Console.WriteLine("You have exited the program. Fuck you");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;

                }
            }

            static void AddProductMenu(List<Product> inventory)
            {
                Console.WriteLine("[1] Book");
                Console.WriteLine("[2] Electronics");
                Console.WriteLine("[3] Clothing");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Book b = new Book();
                        FillCommonFields(b);
                        Console.Write("Author: ");
                        b.Author = Console.ReadLine();
                        inventory.Add(b);
                        break;

                    case 2:
                        Electronics e = new Electronics();
                        FillCommonFields(e);
                        Console.Write("Warranty (year): ");
                        e.WarrantyYears = int.Parse(Console.ReadLine());
                        inventory.Add(e);

                        break;

                    case 3:
                        Clothing c = new Clothing();
                        FillCommonFields(c);
                        Console.Write("Size: ");
                        c.Size = Console.ReadLine();
                        inventory.Add(c);
                        break;

                    default:
                        Console.WriteLine("Invalid option choose again");
                        break;
                }
            }

            static void FillCommonFields(Product p)
            {
                Console.Write("Name: ");
                p.Name = Console.ReadLine();
                Console.Write("Brand: ");
                p.Brand = Console.ReadLine();
                Console.Write("Price: ");
                p.Price = double.Parse(Console.ReadLine());
            }

            static void ListProducts(List<Product> products)
            {
                foreach (Product p in products)
                {
                    Console.WriteLine(p.ProductDetails());
                }
            }


            static double CalculateTotalValue(List<Product> products)
            {
                double sum = 0;

                foreach (Product p in products)
                {
                    sum += p.Price;
                }

                Console.WriteLine($"The total sum of all the products is: {sum} dollars.");
                
                return sum;
            }

            static void ChangeGlobalDiscount()
            {
                Console.Write("New discount in %: ");
                double percent = double.Parse(Console.ReadLine());
                Product.SetGlobalDiscountPercent(percent);
            }
        }
    }
}
