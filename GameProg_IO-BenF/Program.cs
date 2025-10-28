using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Threading;

namespace GameProg_IO_BenF
{
    internal class Program
    {


        static void Main(string[] args)
        {
            string path = @"Data\score.txt";

            List<string> scores = new List<string>();

            string[] oldscores = File.ReadAllLines(path);

            for (int i = 0; i < oldscores.Length; i++)
            {
                scores.Add(oldscores[i]);
            }

            Random random = new Random();
            int randomscore = random.Next(0, 1001);

            Console.WriteLine("Generating Random Score...");
            Thread.Sleep(1000);
            Console.WriteLine("Score: " + randomscore);

            Thread.Sleep(1000);
            while (true)
            {
                Console.WriteLine("Enter 3 initials!");
                string userInput = Console.ReadLine();

                if(userInput.Length == 3)
                {
                   File.WriteAllText(path, $"{randomscore} {userInput}");
                   break;
                }
            }

            Console.ReadKey(true);

        }
    }
}
