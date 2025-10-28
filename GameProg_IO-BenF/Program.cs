using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Threading;
using System.Diagnostics;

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
                    scores.Add ($"{randomscore} {userInput}");
                    scores.Sort();
                    scores.Reverse();
                    File.WriteAllLines(path, scores);
                    break;
                }

            }

            Console.WriteLine("Scores:");
            
            foreach (string score in scores)
            {
                Console.WriteLine(score);
            }

            Process notepad = Process.Start("notepad.exe", path);
            notepad.WaitForExit();
            Console.WriteLine("Notepad was closed");

            Console.ReadKey(true);

        }
    }
}
