namespace AlgorithmsDesign
{
    internal class Program
    {
        static void Main(string[] args)
        {

            while (true)
            {
                Console.WriteLine("welcome to our system");
                Console.WriteLine("Choose a services you need:");
                Console.WriteLine("1. add two numbers");


                int option = int.Parse(Console.ReadLine());

                switch (option)
                {

                    case 1:

                        Console.WriteLine("enter first number");
                        int number1 = int.Parse(Console.ReadLine());

                        Console.WriteLine("enter second number");
                        int number2 = int.Parse(Console.ReadLine());

                        int sum = number1 + number2;
                        Console.WriteLine("the sum is " + sum);
                        break;

                

                    default:
                        Console.WriteLine("invalid option");
                        break;
                }

                Console.WriteLine("press any key to continue...");
                Console.ReadKey();

                Console.Clear();
            }






        }

    
    }
}
