using System.Runtime.InteropServices;
using System.Threading.Channels;

namespace Assignment_5._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----- Last Word Length -----");
            Console.WriteLine("Input word: Hello World");
            Console.Write($"The last word is: ");
            LastWord("Hello World");
            Console.WriteLine("Input word:  fly me to the moon ");
            Console.Write($"The last word is: ");
            LastWord(" fly me to the moon ");

            Console.WriteLine("\n----- Ascending Progression -----");
            Console.WriteLine("How many numbers to print: 10");
            AscendingProgression(10);

            Console.WriteLine("\n\n----- Descending Progression -----");
            Console.WriteLine("How many numbers to print: 10");
            DescendingProgression(10);

            Console.WriteLine("\n\n----- Palindrome Check -----");
            IsPalindrome("RADAR");



        }

        static void LastWord(string s)
        {
            s = s.Trim(' ',',','!','?','.');
            string[] word = s.Split(' ', ',');

            string Last = "";

            for (int i = 0; i < word.Length; i++)
            {
                word[i] = word[i].Trim(',', '!', '?', '.');
                Last = word[i];

            }

            Console.WriteLine($"{Last} with length {Last.Length}.");

        }

        static void AscendingProgression(int n)
        {
            if (n > 0)
            {
                AscendingProgression(n - 1);
                Console.Write(n + " ");

            }

        }

        static void DescendingProgression(int n)
        {
            if (n > 0)
            {
                Console.Write(n + " ");
                DescendingProgression(n - 1);
            }
        }

        static void IsPalindrome(string s)
        {
            string reversed = "";

            void StringRecursion(string str)
            {
                if (str.Length > 0)
                {
                    reversed += str[str.Length - 1];                    
                    StringRecursion(str.Substring(0, str.Length - 1));
                    /* also backwards
                    StringRecursion(str.Substring(1));
                    reversed += str[0];
                    */
                }
            }

            StringRecursion(s);

            Console.WriteLine("original: " + s);
            Console.WriteLine("reversed: " + reversed);

            if (s == reversed)
                Console.WriteLine("The string is Palindrome.");
            else
                Console.WriteLine("The string is NOT a Palindrome.");
        }
    }
}
