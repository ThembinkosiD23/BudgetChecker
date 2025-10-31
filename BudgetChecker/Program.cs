using System.Diagnostics.Metrics;
using System.Security.Cryptography.X509Certificates;

internal class Program
{



    public static void AddExpense()
    {
        Console.WriteLine("You have selected the AddExpense");
        Console.WriteLine("Press Enter to return to the menu...");
        Console.ReadLine();
    }
    public  static void ViewSummary()
    {
        Console.WriteLine("You have selected the ViewSummary");
        Console.WriteLine("Press Enter to return to the menu...");
        Console.ReadLine();
    }
    public static void ListExpense()
    {
        Console.WriteLine("You have selected the ListExpense");
        Console.WriteLine("Press Enter to return to the menu...");
        Console.ReadLine();
    }
    public static void EditOrDelete()
    {
        Console.WriteLine("You have selected the edit/delete");
        Console.WriteLine("Press Enter to return to the menu...");
        Console.ReadLine();

    }

    public static void ChooseOption(string option)
    {
        switch (option)
        {
            case "1":
              AddExpense();
              break;
            case "2":
                ViewSummary();
                break;
            case "3":
                ListExpense();
                break;
            case "4":
                EditOrDelete();
                break;
        }
       // return option;
    }

    public static void ShowMenu()
    {
        while (true)
        {
            Console.WriteLine("Welcome to Budget Checker");
            Console.WriteLine("1. Add Expense");
            Console.WriteLine("2. View Summary");
            Console.WriteLine("3. List All Expenses");
            Console.WriteLine("4. Edit/Delete Expense");
            Console.WriteLine("5.Exit");

            Console.WriteLine("Enter your choice:");
            var option = Console.ReadLine();

            if (option == "5")
            {
                Console.WriteLine("Goodbye!");
                break;
            }

            ChooseOption(option ?? "");


        }

    }


    private static void Main(string[] args)
    {
        ShowMenu();

    }

}

