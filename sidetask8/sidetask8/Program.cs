namespace sidetask8;

    internal class Program
    {
        static void Main(string[] args)
        {
        NumberList list = new();
        Console.Write("How many numbers? ");
        int count = Convert.ToInt32(Console.ReadLine());
        for (int i = 0; i < count; i++)
        {
            Console.Write("Enter number: ");
            int number = Convert.ToInt32(Console.ReadLine());
            try
            {
                list.AddNumber(number);
            }
            catch (DuplicateNumberException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        StringChecker checker = new();
        Console.Write("Enter a string: ");
        string input = Console.ReadLine();
        try
        {
            checker.CheckVowels(input);
            Console.WriteLine("String is valid, contains vowels.");
        }
        catch (NoVowelsException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
    }
