using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace CoopaMaxi
{
    // Steg 3: 
    // Meny = skapa kunder, lösenord/användarnamn, handla, kolla kundvagn, kassa och logga in/logga ut och sparar information från kunderna.
    // Vi registrerar och kollar om användaren existerar redan eller om du vill regisrera som ny användare
    // Vi har flera olika metoder som anropar så att koden kan köras
    // Metoder = Main, customer log in, customer register och save customer
    // Main metod = Visar att du kan logga in, regisrerar eller avsluta
    // Login customer = användarens namn och lösen, kollar igenom om kunden finns 
    // Register customer = skapar ny kund och vilken bonus den ska ha sedan sparas kunde
    // Save customer = sparar alla kunder i en fil , det existerar nästa gång du kör programmet
    // List customer = läser in kunderna från filen, hämtar dina sprade kunder

    public class Program
    {
       
        static void Main(string[] args)
        {
            List<Customer> customers = new List<Customer>();// lista för alla kunder
            string path = "customers.txt";// sparar kund information i text fil

            // Försöker läsa in tidigare sparade kunder från filen
            // Varje rad i filen innehåller: namn;lösenord;kundtyp
            if (File.Exists(path))
            {
                string[] lines = File.ReadAllLines(path);// läser raden som en text sträng

                foreach (string line in lines)
                {
                    string[] parts = line.Split(';');// array lista som delar upp texten i 3 parts där det finns semikolon
                    string name = parts[0];// första delen användarnamn
                    string password = parts[1];// andra delen lösen
                    string level = parts[2];// tredje delen vilken kund är du


                    if (level == "Gold")// Skapar rätt typ av kund beroende på kundnivå

                        customers.Add(new GoldCustomer(name, password));
                    else if (level == "Silver")
                        customers.Add(new SilverCustomer(name, password));
                    else if (level == "Bronze")
                        customers.Add(new BronzeCustomer(name, password));
                }
            }
            else
            {
                customers = new List<Customer> // Om filen inte finns (första gången programmet körs) så skapas tre standardkunder

                {
                  new GoldCustomer("Maria", "maria123"),
                  new SilverCustomer("Noelia", "noelia123"),
                  new BronzeCustomer("Victor", "victor123")
                };

                SaveCustomers(customers); // sparar nya kunder, och om man lägger till
            }


            List<Product> products = new List<Product>// skapar en lista med produkter
            {
                new Product("Apple", 5, 0),
                new Product("Banana", 3, 0),
                new Product("Milk", 12,0),
                new Product("Bread", 15,0),
                new Product("Eggs (6-pack)", 20, 0),
                new Product("Cheese", 30, 0),
                new Product("Butter", 25, 0),
                new Product("Pasta", 10, 0),
                new Product("Rice", 18, 0),
                new Product("Orange Juice", 22, 0)
            };
            

            Customer loggedInCustomer = null;// start meny innan inlogg

            while (loggedInCustomer == null)// körs tills någon har loggat in
            {
                Console.Clear();
                Console.WriteLine("===================================");
                Console.WriteLine("   Welcome to CoopaMaxi!");
                Console.WriteLine("===================================\n");
                Console.WriteLine("1. Log in");
                Console.WriteLine("2. Register new customer");
                Console.WriteLine("3. Exit");
                Console.Write("\nEnter your choice: ");

                string choice = Console.ReadLine();// gör ditt val 1-3

                if (choice == "1")
                {
                    loggedInCustomer = Login(customers); // försöker logga in
                }
                else if (choice == "2")
                {
                    Register(customers);// registrera ny kund
                    SaveCustomers(customers);// spara direkt efter registrering
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Exiting program...");
                    return; // stänger programmet
                }
                else
                {
                    Console.WriteLine("Invalid option. Please try again.");
                }
            }

            // Meny val
            bool isRunning = true;// kör meny tills man loggar ut

            while (isRunning)// så länge du är inloggad körs menyn
            {
                Console.Clear();
                Console.WriteLine("===================================");
                Console.WriteLine($"Logged in as: {loggedInCustomer.Name} ({loggedInCustomer.GetCustomerLevel()})");
                Console.WriteLine("===================================\n");
                Console.WriteLine("1. Shop");
                Console.WriteLine("2. View cart");
                Console.WriteLine("3. Checkout");
                Console.WriteLine("4. Log out");
                Console.WriteLine("5. Change currency (SEK, EUR, USD)");
                Console.Write("\nEnter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)// vilka meny val du gör, och om du får rabbat beoende på vilken kund du är
                {
                    case "1":// visar produkter i menyval
                        Console.Clear();
                        Console.WriteLine("========== Available Products ==========\n");
                        int productNumber = 1;
                        foreach (Product p in products)
                        {
                            Console.WriteLine($"{productNumber}. {p.Name} - {p.GetConvertedPrice():0.00} {CurrencySettings.CurrencySuffix}");
                            productNumber++;
                        }
                        Console.Write("\nChoose a product by number: ");

                        if (int.TryParse(Console.ReadLine(), out int productChoice) && productChoice >= 1 && productChoice <= products.Count)// int.tryparse omvandlar till text, läsr val och kollar om det är giltigt
                        {
                            Product selectedProduct = products[productChoice - 1];

                            Console.Write($"How many {selectedProduct.Name}s would you like to buy? ");
                            if (int.TryParse(Console.ReadLine(), out int quantity) && quantity > 0)
                            {
                                Product itemToAdd = new Product(selectedProduct.Name, selectedProduct.Price, quantity);//lägger till rätt antal i vagn genom att ska en kopia av produkten
                                loggedInCustomer.AddToCart(itemToAdd);
                                string plural = quantity > 1 ? "s" : "";
                                Console.WriteLine($"{quantity} {selectedProduct.Name}{plural} added to your cart.");// (s) är en singel till plural ändelse, vill du säga apples eller bananas
                            }
                            else
                            {
                                Console.WriteLine("Invalid quantity");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid product choice");
                        }
                        break;

                    case "2":
                        Console.WriteLine("\nCustomer cart:\n");// kopplar ihop med min customer, det gör så att alla produkter visas snyggt
                        Console.WriteLine(loggedInCustomer.ToString());
                        Console.WriteLine("\nPress Enter to continue...");
                        Console.ReadLine();
                        break;

                    case "3":
                        Console.Clear();
                        Console.WriteLine("========== Checkout ==========\n");//visar total summan och rabbat , låter användaren välja att avsluta eller fortsätta handla

                        Console.WriteLine("Items in your cart:\n");
                        Console.WriteLine(loggedInCustomer.ToString());

                        Console.WriteLine($"\nCart total before discount: {loggedInCustomer.GetCartTotal()} {CurrencySettings.CurrencySuffix}");


                        decimal finalPrice = 0;

                        if (loggedInCustomer is GoldCustomer gold)
                        {
                            finalPrice = gold.GetDiscountTotal();
                            Console.WriteLine($"Total after 15% discount: {finalPrice} {CurrencySettings.CurrencySuffix}");
                        }
                        else if (loggedInCustomer is SilverCustomer silver)
                        {
                            finalPrice = silver.GetDiscountTotal();
                            Console.WriteLine($"Total after 10% discount: {finalPrice} {CurrencySettings.CurrencySuffix}");
                        }
                        else if (loggedInCustomer is BronzeCustomer bronze)
                        {
                            finalPrice = bronze.GetDiscountTotal();
                            Console.WriteLine($"Total after 5% discount: {finalPrice} {CurrencySettings.CurrencySuffix}");
                        }
                        else
                        {
                            finalPrice = loggedInCustomer.GetCartTotal();
                            Console.WriteLine($"No discount applied. Total: {finalPrice} {CurrencySettings.CurrencySuffix}");
                        }

                        Console.Write("\nDo you want to continue shopping? (yes/no): ");
                        string answer = Console.ReadLine().ToLower();

                        if (answer == "n")
                        {
                            Console.WriteLine("\nThank you and goodbye!");
                            Environment.Exit(0);// stänger programmet helt
                        }

                        // Empty the cart
                        loggedInCustomer.Cart.Clear();// tömmer vagn efter köp

                        Console.WriteLine("\nThank you for shopping with us!");
                        Console.WriteLine("We hope to see you again at CoopaMaxi!\n");
                        Console.WriteLine("Press Enter to return to the main menu...");
                        Console.ReadLine();
                        break;


                    case "4":
                        Console.WriteLine("Logging out...");
                        isRunning = false;
                        break;

                    case "5":

                        Console.Clear();
                        Console.WriteLine("========== Change Currency ==========\n");
                        Console.WriteLine("1. SEK");
                        Console.WriteLine("2. USD");
                        Console.WriteLine("3. EUR");
                        Console.Write("\nEnter your choice: ");

                        string currencyChoice = Console.ReadLine();

                        switch (currencyChoice)
                        {
                            case "1":
                                CurrencySettings.ExchangeRate = 1.0m;
                                CurrencySettings.CurrencySuffix = "kr";
                                break;
                            case "2":
                                CurrencySettings.ExchangeRate = 10.64m;
                                CurrencySettings.CurrencySuffix = "USD";
                                break;
                            case "3":
                                CurrencySettings.ExchangeRate = 11.25m;
                                CurrencySettings.CurrencySuffix = "EUR";
                                break;
                            default:
                                Console.WriteLine("Invalid choice. Currency remains SEK.");
                                CurrencySettings.ExchangeRate = 1.0m;
                                CurrencySettings.CurrencySuffix = "kr";
                                break;
                        }

                        Console.WriteLine($"Currency set to: {CurrencySettings.CurrencySuffix}");
                        Console.WriteLine("Press Enter to return to the main menu...");
                        Console.ReadLine();
                        break;
                }

            }

        }
        public static Customer Login(List<Customer> customers)// login metod för att logga in en kund
        {
            while (true)// körs tills man lyckats att logga in
            {
                Console.Write("Enter your name: ");
                string name = Console.ReadLine();

                // Försök hitta kunden med det namnet
                Customer customer = customers.FirstOrDefault(c => c.Name == name);// finns kunden med det namnet?


                if (customer == null)// om kunden inte existerar 
                {
                    Console.WriteLine("Customer not found. Would you like to register? (yes/no)");
                    string answer = Console.ReadLine().ToLower();

                    if (answer == "yes")// om du vill registrera, går man till register
                    {
                        return Register(customers); // Registrera ny kund direkt
                    }
                    else
                    {
                        Console.WriteLine("Returning to main menu.");
                        return null; // Tillbaka till meny
                    }


                }

                Console.Write("Enter your password: ");
                string password = Console.ReadLine();

                if (customer.CheckPassword(password))// stämmer lösen?
                {
                    Console.WriteLine($"\nWelcome, {customer.Name}!");
                    return customer; // Inloggad!
                }
                else
                {
                    Console.WriteLine("Wrong password. Please try again.\n");
                }

            }


        }
        public static Customer Register(List<Customer> customers)// kopplat till start menyn, metoden för att registrera ny kund
        {
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            while (customers.Any(c => c.Name == name))// kollar så att ingen har samma namn
            {
                Console.WriteLine("The name is taken. Try another:");
                name = Console.ReadLine();
            }
            Console.Write("Enter your password: ");
            string password = Console.ReadLine();

            Console.Write("Customer level (Gold, Silver, Bronze): ");
            string level = Console.ReadLine().ToLower();

            Customer newCustomer;

            switch (level)// vilken level nya kunden får efter register
            {
                case "gold":
                    newCustomer = new GoldCustomer(name, password);
                    break;
                case "silver":
                    newCustomer = new SilverCustomer(name, password);
                    break;
                case "bronze":
                default:
                    newCustomer = new BronzeCustomer(name, password);
                    break;
            }
            customers.Add(newCustomer);
            Console.WriteLine($"Registration complete. Welcome, {newCustomer.Name}!");
            return newCustomer;
        }
        public static void SaveCustomers(List<Customer> customers)// Sparar alla kunder till filen customers.txt. Varje kund sparas på en rad: namn;lösenord;kundtyp

        {
            List<string> lines = new List<string>();

            // ToDataLine() från Customer metoden för att spara namn och lösen / kund nivå
            foreach (Customer c in customers)
            {
                lines.Add(c.ToDataLine());
            }


            File.WriteAllLines("customers.txt", lines);
            // skriver ut alla kunder till filen
        }

    }
}
