using System;

namespace ChangeString
{
    public class Program
    {
        private static void Main(string[] args)
        {
            Console.Write("String: ");
            string sent = Console.ReadLine();
            Console.Write("Caráter: ");
            char car = Convert.ToChar(Console.ReadLine());
             Console.Write("Será impresso: ");
            for (int i = 0; i < sent.Length; i++)
            {
                if (sent[i] == car)
                {
                    Console.Write("x");
                }
                else
                {
                    Console.Write($"{sent[i]}");
                }
            }
        }
    }
}
