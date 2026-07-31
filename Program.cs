
using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Intrinsics.X86;

namespace MyCalculator
{
    class Program
    {
        static void Main(string[] args)
        {

            //calculator inside a while loop to avoid needless calculator shutdown
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear(); //clears previous data
            
            // 1. Welcome the user to the calculator & ask them to type the first number
                Console.WriteLine("Welcome to the calculator!");
                Console.WriteLine("Please enter the first number: ");

            // 2. Save that first number  -----created while loop to check if the input is a number, if not it will ask the user to try again        
                double firstNum;
                while (double.TryParse(Console.ReadLine(), out firstNum) == false)
                Console.WriteLine("Wrong input, try again...");
                
            // 3. Ask the user what they want to do (+, -, *, /)
                Console.WriteLine("Choose a function: +, -, *, /");

            // 4. Save the math operator
                string mathOperator = Console.ReadLine();
                
                while (mathOperator != "+" && mathOperator != "-" && mathOperator != "*" && mathOperator != "/") //created while loop to ensure proper user input
                {
                  Console.WriteLine("Invalid input, try again..."); 
                    mathOperator = Console.ReadLine();
                }
                

            // 5. Ask the user to type the second number 
                Console.WriteLine("Please enter the second number: ");


            // 6. Save the second number inside a while loop to ensure correct user input
                double secondNum;
                while (double.TryParse(Console.ReadLine(), out secondNum) == false)
                Console.WriteLine("Wrong input, try again...");

            // 8. Do the math and show the result!
                if(mathOperator == "+")
            {
                Console.WriteLine($"the final result is: {firstNum + secondNum}");
            }
            else if(mathOperator == "-")
            {
                Console.WriteLine($"the final result is: {firstNum - secondNum}");
            }
            else if(mathOperator == "*")
            {
                Console.WriteLine($"the final result is: {firstNum * secondNum}");
            }
            else if(mathOperator == "/")
            {
                Console.WriteLine($"the final result is: {firstNum / secondNum}");
            }
            

            //asking to continue or quit the loop
            Console.WriteLine("");
            Console.WriteLine("Do you wish to continue? y/n");
            string finalDes = Console.ReadLine();
            if(finalDes == "n")
            {
                isRunning = false; //ends the loop and calculator will shutdown
                Console.WriteLine("Goodbye!");
            }
            }
        }
    }
}