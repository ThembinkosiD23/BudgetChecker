using System.Diagnostics.Metrics;
using System.Security.Cryptography.X509Certificates;

internal class Program
{
    static List<Expense> expenses = new List<Expense>();

    public static void AddExpense()
    {
        Console.WriteLine("\n--- Add New Expense ---");

        // Ask for a short description of the expense
        Console.Write("Enter expense description: ");
        string description = Console.ReadLine() ?? "No description";

        // Ask for the amount spent, and make sure it’s a valid number
        Console.Write("Enter amount: ");
        decimal amount;

        // Keep asking until the user enters a valid number
        while (!decimal.TryParse(Console.ReadLine(), out amount))
        {
            Console.Write("Invalid input. Please enter a valid number: ");
        }

        // Ask for the date of the expense
        Console.Write("Enter date (yyyy-mm-dd) or press Enter for today: ");
        string dateInput = Console.ReadLine();
        DateTime date;

        // If user just presses Enter, use today's date
        if (string.IsNullOrWhiteSpace(dateInput))
            date = DateTime.Now;
        // If the user types something invalid, show a message and use today's date
        else if (!DateTime.TryParse(dateInput, out date))
        {
            Console.WriteLine("Invalid date, using today's date instead.");
            date = DateTime.Now;
        }

        // Create a new Expense object and add it to the list
        expenses.Add(new Expense
        {
            Description = description,
            Amount = amount,
            Date = date
        });

        Console.WriteLine("Press Enter to return to the menu...");
        Console.ReadLine();

    }
    public static void ViewSummary()
    {
        Console.WriteLine("\n--- Expense Summary ---");

        // Calculate the total of all expenses
        decimal total = 0;
        foreach (var exp in expenses)
        {
            total += exp.Amount;    //Get the amount of all the expenses from the list.
        }

        // Show the total in currency format
        Console.WriteLine($"Total Expenses: {total:C}");
        Console.WriteLine("Press Enter to return to the menu...");
        Console.ReadLine();

        Console.WriteLine("Press Enter to return to the menu...");
        Console.ReadLine();
    }
    public static void ListExpense()
    {
        //check if the list is empty
        if (expenses.Count == 0)
        {
            Console.WriteLine("No expenses recorded yet.");
        }
        else
        {
            foreach (var expense in expenses)   //get details of all the expenses

            {
                Console.WriteLine($"{expense.Date:yyyy-MM-dd} | {expense.Description} | {expense.Amount}");
            }
        }
        Console.WriteLine("Press Enter to return to the menu...");
        Console.ReadLine();
    }
    public static void EditOrDelete()
    {
        Console.WriteLine("\n--- Edit or Delete Expense ---");

        // If there are no expenses, stop here
        if (expenses.Count == 0)
        {
            Console.WriteLine("No expenses to edit or delete.");
            Console.ReadLine();
            return;
        }

        // Show all expenses with numbers 
        for (int i = 0; i < expenses.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {expenses[i].Description} - {expenses[i].Amount:C} on {expenses[i].Date:yyyy-MM-dd}");
        }

        // Ask which expense to edit or delete
        Console.Write("\nEnter the number of the expense to edit/delete: ");
        if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= expenses.Count)
        {
            Console.Write("Enter 'E' to edit or 'D' to delete: ");
            string action = Console.ReadLine()?.ToUpper();

            if (action == "D")
            {
                // Remove the expense from the list
                expenses.RemoveAt(index - 1);
                Console.WriteLine("Expense deleted.");
            }
            else if (action == "E")
            {
                // Edit existing details
                Console.Write("New description (leave blank to keep current): ");
                string newDesc = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newDesc))
                    expenses[index - 1].Description = newDesc;

                Console.Write("New amount (leave blank to keep current): ");
                string newAmount = Console.ReadLine();
                if (decimal.TryParse(newAmount, out decimal amt))
                    expenses[index - 1].Amount = amt;

                Console.Write("New date (leave blank to keep current): ");
                string newDate = Console.ReadLine();
                if (DateTime.TryParse(newDate, out DateTime dt))
                    expenses[index - 1].Date = dt;

                Console.WriteLine("Expense updated.");
            }
        }
        else
        {
            Console.WriteLine("Invalid selection.");
        }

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


class Expense
{
    public string Description { get; set; } 
    public decimal Amount { get; set; }  
    public DateTime Date { get; set; }
}
