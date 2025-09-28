// See https://aka.ms/new-console-template for more information

namespace HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Здесь массивы заданий 1-4

            int[] numberOfFibonacci = {0,1,1,2,3,5,8,13};

            string[] mouths = {"January", "February", "March", "April", "May", "June", "July", "August", "September", "Octeober", "Noveber", "December"};

            int[][] matrix = new int[3][] { new []{ 2, 3, 4 }, new []{ 4, 9, 16 }, new [] {8, 27, 64 } };

            // массивы для заданий 5 и 6.

            int[] array = { 1, 2, 3, 4, 5 };
            int[] array2 = { 7, 8, 9, 10, 11, 12, 13 };
            Array.Copy(array, 0, array2, 0, 3);
        }
    }
}