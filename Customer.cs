
namespace CoopaMaxi
{
    // steg 2: klassen customer ska ge information på vad en kund i vår butik ska kunna
    // publik gör klassen tillgänglig överallt
    // innehåll = lista, string metoder
    // metoder = kunder, kundvagn, kostnad, lösenord och information om kunden, rabatter, produkter och priser total
    // Arv = från klassen customer = tre st, gold-silver och Bronze. skapa rabatter för vilken typ av kund du är
    // properties = public och private, lista av producter
    public class Customer
    {
        public string Name { get; private set; } // kan ej ändras bara synlig
        public string Password { get; private set; } // lösenordet kan bara läsas utanför klassen(public och kan endast sättas inuti klassen (private set
        public List<Product> Cart { get; set; }// lista med varor

        public Customer(string name, string password)// när man skapar en ny kund så skickas informationen och en tom kundvagn skapas
        {
            Name = name;
            Password = password;
            Cart = new List<Product>();//tom kundvagn redo att fyllas
        }
        public void AddToCart(Product product)// lägger till produkter i vagn
        {
            Product existingProduct = Cart.Find(p => p.Name == product.Name);// kollar om produkten finns i kundvagnen
            if (existingProduct != null)
            {
                existingProduct.Quantity += product.Quantity;// öka existerande produkt
            }
            else
            {
                Cart.Add(product);// lägg till produkt
            }
        }
        public decimal GetCartTotal()// samla pris för antal och vara, skicka tillbaka total summan
        {
            decimal total = 0;// startar räknaren från 0
            foreach (Product product in Cart)// går igenom produkter
            {
                total += product.GetTotalPrice();// lägger till varje produkts total pris
            }
            return total;// skickar totalet
        }
        public bool CheckPassword(string input) // bool true/ false, input kollar om det stämmer överens med vad användaren skrev 
        {
            return input == Password;// private Password i klassen
        }

        // ToString: Skriver ut kundinfo + varukorg snyggt
        public override string ToString()
        {
            string info = $"Customer: {Name}\n";
            // döljer lösenord istället för att visa text
            string maskedPassword = new string('*', Password.Length);// stjärnor syns istället för koden för att gömma
            info += $"Password: {maskedPassword}\n";
            info += $"Customer level: {GetCustomerLevel()} ({GetDiscount() * 100}% discount)\n\n";// vilken kund nivå det är

            if (Cart.Count == 0)// om den är tom skrivs det ut direkt
            {
                info += "Cart is empty.\n";
                return info;
            }

            info += "Cart:\n";
            info += "----------------------------------------\n";

            decimal totalBeforeDiscount = 0;

            foreach (Product p in Cart)// går igenom alla produkter i vagnen 
            {
                decimal convertedPrice = p.GetConvertedPrice();
                decimal lineTotal = convertedPrice * p.Quantity;
                info += $"{p.Name,-10} - {p.Quantity} pcs × {convertedPrice:0.00} {CurrencySettings.CurrencySuffix} = {lineTotal:0.00} {CurrencySettings.CurrencySuffix}\n";
                totalBeforeDiscount += lineTotal;
            }

            info += "----------------------------------------\n";
            decimal discountAmount = totalBeforeDiscount * GetDiscount();
            decimal totalAfterDiscount = totalBeforeDiscount - discountAmount;

            // skriver ut total summan inna och efter
            info += $"Total before discount: {totalBeforeDiscount} {CurrencySettings.CurrencySuffix}\n";
            info += $"Discount: {GetDiscount() * 100}%\n";
            info += $"Total after discount: {totalAfterDiscount} {CurrencySettings.CurrencySuffix}\n";

            return info;
        }
        // Returnerar namnet på kundens nivå: Gold, Silver eller Bronze
        public string GetCustomerLevel()// vilken nivå av kund du är
        {
            if (this is GoldCustomer)
                return "Gold";
            else if (this is SilverCustomer)
                return "Silver";
            else if (this is BronzeCustomer)
                return "Bronze";
            else
                return "Unknown";
        }
        
        //metod för att spara kunddata snyggt till fil
        public string ToDataLine()// sparar kundens information
        {
            string level = GetCustomerLevel();
            return $"{Name};{Password};{level}";
        }


        // Returnerar rabattsats som decimal beroende på typ av rabatt
        public decimal GetDiscount()
        {
            if (this is GoldCustomer)
                return 0.15m;
            else if (this is SilverCustomer)
                return 0.10m;
            else if (this is BronzeCustomer)
                return 0.05m;
            else
                return 0m;
        }

    }
    public class GoldCustomer : Customer// vi skapar ett arv av klassen customer
    {
        public GoldCustomer(string name, string password) : base(name, password)// anropar big daddys kontruktor
        {

        }
        public decimal GetDiscountTotal()// guld kunder får rabbat, hur mycket de får?
        {
            decimal total = GetCartTotal();// totalt från base klassen
            decimal discount = total * 0.15m;// 15% rabbat, tvungen att ha med m i slutet för att det är decimal
            return total - discount;// total pris efter rabbat
        }
    }
    public class SilverCustomer : Customer// repetera från gold
    {
        public SilverCustomer(string name, string password) : base(name, password)
        {
          
        }
        public decimal GetDiscountTotal()
        {
            decimal total = GetCartTotal();
            decimal discount = total * 0.10m;//tvungen att ha med m i slutet för att det är decimal
            return total - discount;
        }
    }
    public class BronzeCustomer : Customer
    {
        public BronzeCustomer(string name, string password) : base(name, password)
        {

        }
        public decimal GetDiscountTotal()
        {
            decimal total = GetCartTotal();
            decimal discount = total * 0.05m;//tvungen att ha med m i slutet för att det är decimal
            return total - discount;
        }
    }


}
