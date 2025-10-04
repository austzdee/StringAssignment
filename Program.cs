using System;
using System.Text;


namespace StringAssignments
{
    class Program
    {
        static void Main(string[] args)
        {

            // 1. Concatenates three strings.
            
            string FirstName ;
            string MiddleName;
            string LastName;
            Console.WriteLine("Hi, Please enter your Firstname");
            FirstName = Console.ReadLine();
            Console.WriteLine("Next enter your Middlename");
            MiddleName = Console.ReadLine();
            Console.WriteLine("Finally, enter your Lastname");
            LastName = Console.ReadLine();

            // Concatenate the strings

            string FullName = FirstName + " " + MiddleName + " " + LastName;
            Console.WriteLine("Thank you  " + FullName + "  for your Petronage! We hope to meet you again! \n Bye");

            // 2.Converts a string(Fullname) to uppercase.

            string UpperCaseString = FullName.ToUpper();

            Console.WriteLine("Your name in uppercase is: " + UpperCaseString);

            // 3. Creates a Stringbuilder and builds a paragraph of text, one sentence at a time.

            StringBuilder paragraph = new StringBuilder();
            paragraph.AppendLine("Learning C# is a great way to start understanding object-oriented programming.");
            paragraph.AppendLine("C# is a versatile language that can be used for a variety of applications, from web development to game design.");
            paragraph.AppendLine("By practicing with small exercises like this, you can quickly build your confidence and problem-solving skills. ");
            paragraph.AppendLine("Keep up the good work, and don't be afraid to experiment and try new things!");

            // Print the paragraph
            Console.WriteLine("\n Here is a paragraph about learning C#:\n"  + paragraph.ToString());
            // Keep the console window open until a key is pressed
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();

        }
    }
}