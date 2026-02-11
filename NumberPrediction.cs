using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumberPredictionGame
{
    internal class NumberPrediction
    {

        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Random number prediction !!!");
            Console.WriteLine("You have 10 chances only to predict correct number..!  Otherwise you are out of the game.");



            Random obj1 = new Random();
            int rand = obj1.Next(1, 101);


            bool gameWon = false;
            int attempts = 1;
            while (attempts <= 10 && gameWon != true)
            {
                Console.WriteLine();
                Console.Write("Predict a number : ");
                int myNum = int.Parse(Console.ReadLine());
                if (myNum == rand)
                {

                    Console.WriteLine($"Bravooo... You guessed correct number in {attempts++} attempts.");
                    gameWon = true;
                }
                else if (myNum > rand)
                {

                    Console.WriteLine($"Attempt :{attempts},value is Too High");
                    Console.WriteLine($"*****   {10 - attempts} attempts are left    *****");
                    attempts++;


                }
                else if (myNum < rand)
                {

                    Console.WriteLine($"attempt :{attempts} ,value is Too Low");
                    Console.WriteLine($"*****   {10 - attempts} attempts are left    *****");
                    attempts++;

                }
                else
                {

                    Console.WriteLine("Value should be a positive integer");
                    Console.WriteLine(rand);
                    Console.WriteLine($"*****   {10 - attempts} attempts are left    *****");
                    Console.WriteLine("attempt not deducted, play carefully");
                }
            }


        }

    }
}
