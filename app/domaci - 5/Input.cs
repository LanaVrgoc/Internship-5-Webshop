
namespace dump_domaci_5
{
    static class Input
    {
        public static string ReadText(string message)
        {
            Console.Write(message + ": ");
            return (Console.ReadLine() ?? "").Trim();
        }
        public static int ReadIntegerNumber(string message)
        {
            int number;
            while (!int.TryParse(ReadText(message), out number))
            {
                Console.WriteLine("Morate upisati broj.");
            }
            return number;
        }
        public static double ReadDoubleNumber(string message)
        {
            double number;
            while (!double.TryParse(ReadText(message), out number))
            {
                Console.WriteLine("Morate upisati broj.");
            }
            return number;
        }
        public static bool Confirm(string question)
        {
            while (true)
            {
                string answer = Input.ReadText(question + " (y/n)");
                if (answer.ToLower() == "y")
                    return true;
                else if (answer.ToLower() == "n")
                    return false;
                else
                    return false;
            }
        }
        public static Category InputCategory(string message)
        {
            int choiceCategory = Input.ReadIntegerNumber(message);
            while (choiceCategory > 4 || choiceCategory < 0)
            {
                Console.WriteLine("Krivi unos");
                choiceCategory = Input.ReadIntegerNumber(message);
            }
            return (Category)(choiceCategory - 1);
        }
    }
}
