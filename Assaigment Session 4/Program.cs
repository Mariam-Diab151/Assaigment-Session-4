
using System;

class Program
{
    static void Main()
    {
        // السؤال الاول

        double[] prices = { 25.5, 40.0, 33.75 };

        Console.WriteLine(prices[1]);

        // السؤال التاني
        int[,] shelfCopies = new int[2, 2];

        shelfCopies[0, 0] = 3;
        shelfCopies[0, 1] = 5;

        shelfCopies[1, 0] = 1;
        shelfCopies[1, 1] = 4;

        Console.WriteLine(shelfCopies[1, 0]);

        // السؤال التالت 
        PrintWelcomeMessage();
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }


        // السؤال الرابع

        PrintBookTitle("Clean Code");
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }

        // السؤال الخامس 
        int pages = 400;

        AddBonusPages(pages);

        Console.WriteLine(pages);

        static void AddBonusPages(int pages)
        {
            pages += 50;
        }

        //السؤال السادس 
        double[] discountPrices = { 25.5, 40.0 };

        ApplyDiscount(discountPrices);

        Console.WriteLine(discountPrices[0]);
        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }


        //السؤال السابع

        static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }

        int bonusPages = 400;

        AddBonusPagesByRef(ref bonusPages);

        Console.WriteLine(bonusPages);

        //السؤال الثامن 
        ReplaceArray(ref discountPrices);

        Console.WriteLine(discountPrices.Length);
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }

        //السؤال التاسع 
        PrintBookInfo("Clean Code");

        PrintBookInfo("C# Basics", 450);
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine("Book: " + title);
            Console.WriteLine("Pages: " + pages);
        }
        // السؤال العاشر

        PrintBookInfo(pages: 500, title: "programming");

    }

}