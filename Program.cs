using System;
using System.Collections.Generic;

namespace ArrayAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // --- PART 1: STRING ARRAY ---
            // Create a one-dimensional array of strings
            string[] stringArray = { "Apple", "Banana", "Orange", "Mango", "Grapes" };

            // Ask the user to select an index
            Console.WriteLine("Select an index (0 to 4) from the string array:");
            string stringInput = Console.ReadLine();

            // Try to convert input to integer and catch errors
            try
            {
                int stringIndex = Convert.ToInt32(stringInput);

                // Display the item if index exists
                Console.WriteLine("You selected: " + stringArray[stringIndex]);
            }
            catch
            {
                // If the user enters an invalid index or invalid input
                Console.WriteLine("That index does not exist in the string array.");
            }

            Console.WriteLine("----------------------------------------------");

            // --- PART 2: INTEGER ARRAY ---
            // Create a one-dimensional array of integers
            int[] intArray = { 10, 20, 30, 40, 50 };

            // Ask the user to select an index
            Console.WriteLine("Select an index (0 to 4) from the integer array:");
            string intInput = Console.ReadLine();

            // Try to convert input and catch errors
            try
            {
                int intIndex = Convert.ToInt32(intInput);

                // Display the item if index exists
                Console.WriteLine("You selected: " + intArray[intIndex]);
            }
            catch
            {
                // If the user enters an invalid index or invalid input
                Console.WriteLine("That index does not exist in the integer array.");
            }

            Console.WriteLine("----------------------------------------------");

            // --- PART 3: LIST OF STRINGS ---
            // Create a List of strings
            List<string> stringList = new List<string>()
            {
                "Canada", "Lebanon", "Germany", "Turkey", "France"
            };

            // Ask the user to select an index
            Console.WriteLine("Select an index (0 to 4) from the string list:");
            string listInput = Console.ReadLine();

            // Try to convert input and catch errors
            try
            {
                int listIndex = Convert.ToInt32(listInput);

                // Display item if index exists
                Console.WriteLine("You selected: " + stringList[listIndex]);
            }
            catch
            {
                // If the user enters an invalid index or invalid input
                Console.WriteLine("That index does not exist in the list.");
            }

            // Pause the screen
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
