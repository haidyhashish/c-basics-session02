
using System;

class Book
{
    public string Title;
    public int Pages;
}

class Program
{
    static void Main()
    {
        // Q01: Create Book Object
        Book book = new Book();

        book.Title = "Clean Code";
        book.Pages = 464;

        object bookObject = book;

        Console.WriteLine("Q01:");
        Console.WriteLine(bookObject);


        // Q02: Object Methods
        Console.WriteLine("\nQ02:");

        Console.WriteLine(book.ToString());
        Console.WriteLine(book.Equals(book));
        Console.WriteLine(book.GetHashCode());
        Console.WriteLine(book.GetType());


        // Q03: Fix the Error
        Console.WriteLine("\nQ03:");

        // int pages = "464"; // Compile-time error

        int correctPages = 464;

        Console.WriteLine(correctPages);


        // Q04: Try, Catch, Finally
        Console.WriteLine("\nQ04:");

        try
        {
            int number = 10;
            int divisor = 0;

            int result = number / divisor;

            Console.WriteLine(result);
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero");
        }
        finally
        {
            Console.WriteLine("Done");
        }


        // Q05: Implicit Conversion
        Console.WriteLine("\nQ05:");

        int pagesForDouble = 300;

        double doublePages = pagesForDouble;

        Console.WriteLine(doublePages);


        // Q06: Explicit Conversion
        Console.WriteLine("\nQ06:");

        double price = 49.99;

        int intPrice = (int)price;

        Console.WriteLine(intPrice);


        // Q07: Convert Class
        Console.WriteLine("\nQ07:");

        string pagesText = "464";

        int convertedPages = Convert.ToInt32(pagesText);

        Console.WriteLine(convertedPages);


        // Q08: Parse and TryParse
        Console.WriteLine("\nQ08:");

        string yearText = "2023";

        int year = int.Parse(yearText);

        Console.WriteLine(year);

        string badText = "abc";

        int numberResult;

        bool isValid = int.TryParse(badText, out numberResult);

        if (isValid)
        {
            Console.WriteLine(numberResult);
        }
        else
        {
            Console.WriteLine("Invalid number");
        }


        // Q09: Convert int to string
        Console.WriteLine("\nQ09:");

        int pages = 464;

        string pagesString = pages.ToString();

        Console.WriteLine(pagesString);
        Console.WriteLine(pagesString.GetType());


        // Q10: Boxing and Unboxing
        Console.WriteLine("\nQ10:");

        int copies = 100;

        object boxedCopies = copies;

        int unboxedCopies = (int)boxedCopies;

        Console.WriteLine(boxedCopies);
        Console.WriteLine(unboxedCopies);
    }
}
