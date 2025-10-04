namespace HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задание 1

            int firstNumber = 0;
            int secondNumber = 1;
            int thirdNumber = 0;
            for (int index = 0; index < 10; index++)
            {
                Console.WriteLine(firstNumber);
                thirdNumber = firstNumber + secondNumber;
                secondNumber = thirdNumber;
                firstNumber = thirdNumber - firstNumber;

            }

            //Задание 2

            for (int index = 2; index <= 20; index++)
            {
                if (index % 2 == 0)
                    Console.Write(" {0}", index);
            }

            //Задние 3

            for (int firstMultiplier = 1; firstMultiplier <= 5; firstMultiplier++)
            {
                for (int secondMultiplier = 1; secondMultiplier <= 9; secondMultiplier++)
                {
                    Console.WriteLine("{0} * {1} = {2}", firstMultiplier, secondMultiplier, firstMultiplier * secondMultiplier);
                }
            }

            // Задание 4

            string password = "qwerty";
            string enterPassword = "";
            do
            {
                Console.WriteLine("Enter the password");
                enterPassword = Console.ReadLine();
                if (enterPassword == password)
                    break;
            }while (password == enterPassword);
            Console.WriteLine("Corect password");

        }
    }
}