// See https://aka.ms/new-console-template for more information
//Willow Marquez    
//.NET I/C# (R01)
//5/31/26
using System;

namespace ExceptionHandlingDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            string doAnother;
            //loop 3.1
            do
            {
                try
                {
                    Console.Write("Please enter num1: ");
                    string num1str = Console.ReadLine();
                    int num1 = int.Parse(num1str);

                    Console.Write("Please enter num2: ");
                    string num2str = Console.ReadLine();
                    int num2 = int.Parse(num2str);
                    //integer division
                    Console.WriteLine("Num1/Num2: {0}", num1 / num2);
                }

                //4.2
                catch (System.FormatException)
                {
                    Console.WriteLine("Not a number!");
                }
                catch (System.OverflowException)
                {
                    Console.WriteLine("Number is too small or large");
                }

                //4.3
                catch (System.DivideByZeroException)
                {
                    Console.WriteLine("Cannot divie by zero");
                }
                //4.1 
                catch (Exception exc)
                {
                    Console.WriteLine("Error! " + exc.Message + "\nException type: " + exc.GetType());
                }

                catch
                {
                    Console.WriteLine("There was an error!");
                }
                //5.1
                finally
                {
                    Console.WriteLine("This section always excecutes!");
                }


                Console.Write("Do another (y/n): ");
                doAnother = Console.ReadLine();
            } while (doAnother == "y");
        }

    }
}

