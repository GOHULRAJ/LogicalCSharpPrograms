using CSharpPrograms.StringTasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpPrograms
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter an Integer Number");
            string input = Console.ReadLine();
            bool result = int.TryParse(input, out int choise);
            if (result)
            {
                switch (choise) {
                    case 1:
                        //Reverse a String
                        ReverseAString rs = new ReverseAString();
                        Console.WriteLine(rs.ReverseString("Hello"));
                        break;
                    case 2:
                        ReverseEachWordinaSentence rew = new ReverseEachWordinaSentence();
                        Console.WriteLine(rew.fun_ReverseEachWordinaSentence("Hello World"));
                        break;
                    default:
                        break;
                }

            }

        }
    }
}
