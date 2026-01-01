namespace AlgorithmsDesign
{
    internal class Program
    {
        static void Main(string[] args)
        {

            while (true)
            {
                Console.WriteLine("welcome to our system:");
                Console.WriteLine("Choose a services you need:");
                Console.WriteLine("1. add two numbers");
                Console.WriteLine("2. find the average");
             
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

                    case 2:
                        Console.WriteLine("Enter how many numbers you need :");
                        int n = int.Parse(Console.ReadLine());
                        int[] numbers = new int[n]; //allocating array of size n
                        for (int i = 0; i < n; i++)
                        {
                            Console.WriteLine("Enter number : ");
                            numbers[i] = int.Parse(Console.ReadLine());
                        }
                        int total = 0;
                        for (int i = 0; i < n; i++)
                        {
                            total += numbers[i];
                        }
                        float average = (float)total / n;
                        Console.WriteLine("The average is: " + average);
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
