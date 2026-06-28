namespace sidetask8;
class DuplicateNumberException : Exception
{
    public DuplicateNumberException(string message) : base(message) { }
}

class NumberList
{
    private List<int> numbers = [];

    public void AddNumber(int number)
    {
        foreach (var item in numbers)
        {
            if (item == number)
                throw new DuplicateNumberException($"Duplicate number found: {number}");
        }
        numbers.Add(number);
    }
}

class NoVowelsException : Exception
{
    public NoVowelsException(string message) : base(message) { }
}

class StringChecker
{
    public void CheckVowels(string input)
    {
        string vowels = "aeiouAEIOU";
        foreach (var item in input)
        {
            if (vowels.Contains(item))
                return;
        }
        throw new NoVowelsException($"The string '{input}' does not contain any vowels.");
    }
}
