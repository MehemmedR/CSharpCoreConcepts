namespace Task6
{
    internal class Program
    {
        static void Main()
        {
            int num = 7;
            Console.WriteLine(num.IsOdd());
            Console.WriteLine(num.IsEven());

            string text = "Hello123";
            Console.WriteLine(text.HasDigit());

            string password = "Test123A";
            Console.WriteLine(password.CheckPassword());

            string word = "sAlAm";
            Console.WriteLine(word.Capitalize());

            string sentence = "Hello World";
            Console.WriteLine(sentence.Substring(6));
            Console.WriteLine(sentence.Substring(0, 5));
            Console.WriteLine(sentence.Contains("World"));
            Console.WriteLine(sentence.Contains('H'));
        }
    }
}
