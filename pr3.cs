default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter a valid number.");
            }
            catch (InvalidExpenseException ex)
            {
                Console.WriteLine("Expense Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected Error: " + ex.Message);
            }
        }
    }

    // Add Food Expense
    static void AddFoodExpense(ExpenseManager manager)
    {
        Console.Write("Enter Expense ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Description: ");
        string description = Console.ReadLine();

        Console.Write("Enter Amount: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        FoodExpense expense = new FoodExpense(
            id,
            description,
            amount,
            DateTime.Now
        );

        manager.AddExpense(expense);
    }

    // Add Travel Expense
    static void AddTravelExpense(ExpenseManager manager)
    {
        Console.Write("Enter Expense ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Description: ");
        string description = Console.ReadLine();

        Console.Write("Enter Amount: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        TravelExpense expense = new TravelExpense(
            id,
            description,
            amount,
            DateTime.Now
        );

        manager.AddExpense(expense);
    }
}