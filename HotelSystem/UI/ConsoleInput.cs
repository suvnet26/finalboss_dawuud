using System.Globalization;

namespace HotelSystem.UI;

//Hantera inmatning från användaren. Static betyder att vi inte behöver göra new
//vi skriver bara ConsoleInput.ReadInt(...).
//varje metod frågar om och om igen tills användaren skriver något giltigt.
// så programmet kraschar inte om man skriver text istället för ett tal.
public static class ConsoleInput
{
    public static string ReadString(string text)
    {
        Console.Write(text);
        return Console.ReadLine() ?? "";
    }
    public static int ReadInt(string text)
    {
        while (true)
        {
            Console.Write(text);
            string input = Console.ReadLine() ?? "";
            if(int.TryParse(input, out int number))
            {
                return number;
            }
            Console.WriteLine("Skriv ett heltal.");
        }
    }
    public static decimal ReadDecimal(string text)
    {
        while (true)
        {
            Console.Write(text);
            string input = (Console.ReadLine() ?? "").Replace(',', '.'); //både 1200,50 och 1200.50 fungerar
            if(decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal number))
            {
                return number;
            }
            Console.WriteLine("SKriv ett tal.");
        }
    }
    //Datum i formatet 2026-12-12
    public static DateTime ReadDate(string text)
    {
        while (true)
        {
            Console.Write(text);
            string input= (Console.ReadLine() ?? "").Trim();
            if(DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out DateTime date))
            {
                return date;
            }
            Console.WriteLine("Ogiltigt datum. Skriv t.ex. 2026-12-12.");
        }
    }
    //Tom svar betyder dagens datum
    public static DateTime ReadDateOrToday(string text)
    {
        while (true)
        {
            Console.Write(text);
            string input = (Console.ReadLine() ?? "").Trim();
            if (input == "")
            {
                return DateTime.Today;
            }
            if(DateTime.TryParseExact(input, "yyyy-MM.dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out DateTime date))
            {
                return date;
            }
            Console.WriteLine("Ogiltigt datum. Skriv t.ex. 2026-12-12.");
        }
    }
    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Tryck Enter för att fortsätta...");
        Console.ReadLine();
    }
}