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
        public static bool TryReadPositiveIdOrCancel(string prompt, out int id)
        {
            id = 0;

            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();

                if (input is null)
                {
                    return false;
                }

                if (!int.TryParse(input, out id) || id < 0)
                {
                    Console.WriteLine("Enter a positive whole number or 0 to go back.");
                    continue;
                }

                return id > 0;
            }
        }
    }
}
