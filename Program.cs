using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace p3
{
    internal class Program
    {
        class expense {
            public int expid;
            public string expcat;
            public double amount;
            public string paymentMode;
            public DateTime date;

            public void addexpense(int id, string category, double amt, string payMode, DateTime dt)
            {
                expid = id;
                expcat = category;
                amount = amt;
                paymentMode = payMode;
                date = dt;
            }


            public void displayexpense()
            {
                Console.WriteLine("Expense ID: " + expid);
                Console.WriteLine("Expense Category: " + expcat);
                Console.WriteLine("Amount: " + amount);
                Console.WriteLine("Payment Mode: " + paymentMode);
                Console.WriteLine("Date: " + date.ToShortDateString());
            }



        }
        static void Main(string[] args)
        {
            List<expense> expenseList = new List<expense>();

            do
            {
                Console.WriteLine("---------------------------");
                Console.WriteLine("Welcome To Expense Tracker.");
                Console.WriteLine("---------------------------");
                Console.WriteLine("1. Add Expense");
                Console.WriteLine("2. Display Expense");
                Console.WriteLine("3. View Total Expense");
                Console.WriteLine("4. Exit");
                Console.WriteLine("---------------------------");
                Console.WriteLine("---------------------------");
  


                Console.Write("Enter your choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        try
                        {
                            expense exp = new expense();
                            Console.WriteLine("---------------------------");
                            Console.Write("Enter Expense ID: ");
                            int id = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Enter Expense Category: ");
                            string category = Console.ReadLine();
                            Console.Write("Enter Amount: ");
                            double amt = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Enter Payment Mode: ");
                            string payMode = Console.ReadLine();
                            DateTime dt = DateTime.Now;
                            Console.WriteLine("---------------------------");

                            exp.addexpense(id, category, amt, payMode, dt);
                            
               
                            expenseList.Add(exp);
                            
                            Console.WriteLine("Expense added successfully!");
                            Console.WriteLine("\n");
                            break;
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Invalid input format. Please try again.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("An error occurred: " + ex.Message);
                        }
                        finally
                        {
                            Console.WriteLine("---------------------------");
                            Console.WriteLine("Returning to main menu...");
                            Console.WriteLine("---------------------------");
                            Console.WriteLine("\n");

                        }
                        break;
                    case 2:
                        try
                        {
                            if (expenseList.Count == 0)
                            {
                                Console.WriteLine("---------------------------");
                                Console.WriteLine("No Expenses to Display... :(");
                                Console.WriteLine("---------------------------");
                                Console.WriteLine("\n");
                            }
                            else
                            {
                                foreach (var exp in expenseList)
                                {
                                    exp.displayexpense();
                                    Console.WriteLine("---------------------------");
                                    Console.WriteLine("\n");
                                }
                            }
                            break;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("An error occurred: " + ex.Message);
                        }
                        finally
                        {
                            Console.WriteLine("Returning to main menu...");
                        }
                        break;
                    case 3:
                        try
                        {
                            double total = 0;
                            foreach (var exp in expenseList)
                            {
                                total += exp.amount;
                            }
                            Console.WriteLine("---------------------------");
                            Console.WriteLine("Total Expense: " + total);
                            Console.WriteLine("---------------------------");
                            Console.WriteLine("\n");

                            break;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("An error occurred: " + ex.Message);
                        }
                        finally
                        {   
                            Console.WriteLine("Returning to main menu...");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Exiting the program. Goodbye!");
                        return;

                }
            } while (true);

        }
    } 
}