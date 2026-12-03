namespace ProjectC_.Controllers
{
    public sealed class ConsoleInputHelper
    {
        public static bool TryReadPositiveId(string prompt, out int id)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out id) && id > 0)
            {
                return true;
            }

            Console.WriteLine("Please enter a positive whole number.");
            return false;
        }
    }
}
