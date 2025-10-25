using System;
using System.Linq;


namespace PSuP_Exercises_Week1._12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a letter: ");
            string letter = Console.ReadLine();

            CheckAndPrint(letter);

        }

        static void CheckAndPrint(string letter)
        {
            if (string.IsNullOrEmpty(letter) || letter.Length != 1 || !char.IsLetter(letter[0])) //first checking
            {
                Console.WriteLine("Invalid character");
            }
            else if (isVowel(letter)) // if the letter is vowel
            {
                Console.WriteLine("Vowel");
            }
            else // if not then it is consonant
            {
                Console.WriteLine("Consonant"); 
            }

        }

        //static bool isConsonant(string letter) //no need to use , isVowel is enough
        //{
        //    string[] consonants = { "b", "d", "f", "g", "h" };
        //    if(consonants.Contains(letter.ToLower()))
        //    {
        //        return true;
        //    }

        //    return false;
        //}

        static bool isVowel(string letter)
        {
            string[] vowels = { "a", "e", "i", "o", "u" };
            return vowels.Contains(letter.ToLower()); //Contains itself returns true or false, so you don't have to use if-else
        }
    }
}
