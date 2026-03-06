using System;
using System.Collections.Generic;

namespace ExpenseTracker
{
    class Program
    {
        static List<Expense> expenses = new List<Expense>();
        static int nextId = 1;

        static void Main(string[] args)
        {
            RunMenu();
        }

        static void RunMenu()
        {
            while (true)
            {
                Console.WriteLine("1. Add Expense");
                Console.WriteLine("2. Show All Expenses");
                Console.WriteLine("3. Show Total Expenses");
                Console.WriteLine("4. Filter By Category");
                Console.WriteLine("5. Exit");

                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddExpense();
                        break;
                    case "2":
                        ShowAllExpenses();
                        break;
                    case "3":
                        ShowTotalExpenses();
                        break;
                    case "4":
                        FilterByCategory();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        static void AddExpense()
        {
           Console.WriteLine("Enter Title:");
              string title = Console.ReadLine();
                Console.WriteLine("Enter Amount:");
                decimal amount;
                while (!decimal.TryParse(Console.ReadLine(), out amount))
                {
                    Console.WriteLine("Invalid amount. Try again:");
                }
                Console.WriteLine("Enter Category:");
                string category = Console.ReadLine();
                DateTime date = DateTime.Now;
                Expense expense = new Expense(nextId++, title, amount, category, date);
                expenses.Add(expense);
                Console.WriteLine("Expense added.");
            Console.WriteLine(
                $"Id: {expense.Id}, Title: {expense.Title}, Amount: {expense.Amount}, Category: {expense.Category}, Date: {expense.Date}");
        }

        static void ShowAllExpenses()
        {
            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses recorded.");
                return;
            }
            foreach (var expense in expenses)
            {
                Console.WriteLine(
                    $"Id: {expense.Id}, Title: {expense.Title}, Amount: {expense.Amount}, Category: {expense.Category}, Date: {expense.Date}");
            }
        }

        static void ShowTotalExpenses()
        {
            Console.WriteLine($"Total Expenses: {expenses.Count}");
                decimal totalAmount = 0;
                foreach (var expense in expenses)
                {
                    totalAmount += expense.Amount;
                }
                Console.WriteLine($"Total Amount: {totalAmount}");
        }

        static void FilterByCategory()
        {
            Console.WriteLine("Enter Category to Filter:");
            string category = Console.ReadLine();
            var filteredExpenses = expenses.FindAll(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            if (filteredExpenses.Count == 0)
            {
                Console.WriteLine("No expenses found for this category.");
                return;
            }
            foreach (var expense in filteredExpenses)
            {
                Console.WriteLine(
                    $"Id: {expense.Id}, Title: {expense.Title}, Amount: {expense.Amount}, Category: {expense.Category}, Date: {expense.Date}");
            }
        }
    }

    class Expense
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }

        public Expense(int id, string title, decimal amount, string category, DateTime date)
        {
            Id = id;
            Title = title;
            Amount = amount;
            Category = category;
            Date = date;
        }
    }
}