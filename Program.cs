using System;

class Program
{
    static void Main()
    {
        double[] prices1 = { 25.5, 40.0, 33.75 };
        Console.WriteLine(prices1[1]); 

        int[,] shelfCopies = new int[2, 2];
        shelfCopies[0, 0] = 3;
        shelfCopies[0, 1] = 5;
        shelfCopies[1, 0] = 1;
        shelfCopies[1, 1] = 4;

        Console.WriteLine(shelfCopies[1, 0]); 

        PrintWelcomeMessage();

        PrintBookTitle("Clean Code");

        int pages = 400;
        AddBonusPages(pages);
        Console.WriteLine(pages); 

        double[] prices = { 25.5, 40.0 };
        ApplyDiscount(prices);
        Console.WriteLine(prices[0]); 

        int pages2 = 400;
        AddBonusPagesByRef(ref pages2);
        Console.WriteLine(pages2); 

        ReplaceArray(ref prices);
        Console.WriteLine(prices.Length); 

        PrintBookInfo("Clean Code");
        PrintBookInfo("Clean Code", 500);

        PrintBookInfo(pages: 450, title: "Clean Code");
    }

    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }

    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }

    static void AddBonusPages(int pages)
    {
        pages += 50;
    }

    static void ApplyDiscount(double[] prices)
    {
        prices[0] -= 5;
    }

    static void AddBonusPagesByRef(ref int pages)
    {
        pages += 50;
    }

    static void ReplaceArray(ref double[] prices)
    {
        prices = new double[] { 10.0, 12.5, 15.0 };
    }

    static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine($"Title: {title}, Pages: {pages}");
    }
}