

using System;
using System.Collections.Generic;

class Program
{
	static void Main(string[] args)
	{
		// Dictionary of English and Ilocano words
		Dictionary<string, string> words = new Dictionary<string, string>();

		words.Add("Hello", "Kablaaw");
		words.Add("Good morning", "Naimbag a bigat");
		words.Add("Good afternoon", "Naimbag a malem");
		words.Add("Good evening", "Naimbag a rabii");
		words.Add("Thank you", "Agyamanak");
		words.Add("Yes", "Wen");
		words.Add("No", "Saan");
		words.Add("Water", "Danum");
		words.Add("Food", "Makan");
		words.Add("Goodbye", "Agpakadan");

		string answer = "Y";

		Console.WriteLine("ENGLISH TO ILOCANO DICTIONARY");

		while (answer == "Y" || answer == "y")
		{
			Console.WriteLine("\nAVAILABLE WORDS:");

			foreach (var item in words)
			{
				Console.WriteLine("- " + item.Key);
			}

			Console.Write("\nEnter the English word to translate: ");
			string input = Console.ReadLine();

			if (words.ContainsKey(input))
			{
				Console.WriteLine("\nTranslation: " + words[input]);
			}
			else
			{
				Console.WriteLine("\nSorry, the word is not in the dictionary.");
			}

			Console.Write("\nDo you want to translate another word? (Y/N): ");
			answer = Console.ReadLine();
		}

		Console.WriteLine("\nThank you for using the program!");
		Console.WriteLine("Goodbye!");

		Console.ReadKey();
	}
}
