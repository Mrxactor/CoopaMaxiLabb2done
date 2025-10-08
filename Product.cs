
namespace CoopaMaxi 
{
   // Steg 1: Klassen produkt ska kunna ge oss information på produkt namn, antal, pris, totalet/antal =
   // Publik gör klassen tillgänglig överallt
   // properties = egenskap av string, decimal och int
   // public Product = en kontruktor med innehåll av klassen och ger information
   // GetTotalPrice = metoden som skall ge oss priset och antalet
   // GetConvertedPricesamt omvärdera eller konvertera om priset när du byter valuta
    public class Product
    {      
            public string Name { get; set; }//namn på varan
            public decimal Price { get; set; }// istället för double för att få bättre noggranhet på priser samt rabbater
            public int Quantity { get; set; }// antal varor eller produkter

            public Product(string name, decimal price, int quantity)
            {
                Name = name;
                Price = price;
                Quantity = quantity;
            }
        public decimal GetTotalPrice()
        {
            return Price * Quantity; // returerar total pris och antal mängd
        }
        public decimal GetConvertedPrice()
        {
            return Math.Round(Price / CurrencySettings.ExchangeRate, 2);// begränsa decimaler
        }

    }

    
    

}
        

        

