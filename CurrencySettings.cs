

namespace CoopaMaxi
{
    // Steg 4: Currency - styr butikens växlingskurs och valutasystem
    // I denna klass bestämmer vi vilken valuta som används (SEK, USD eller EUR).
    // Här finns symbolen (t.ex. kr, $ eller €) och växlingskursen (hur mycket valutan är värd).

    public static class CurrencySettings
    {
        public static string CurrencySuffix = "kr"; // Default SEK, men bestäms oxå av kunden vilken valuta

        public static decimal ExchangeRate = 1.0m;// får rätt summa ändrat baserat på valuta ändring  1kr blir inte 10 dollar t.ex   

    }
}
