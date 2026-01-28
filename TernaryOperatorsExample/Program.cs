namespace TernaryOperatorsExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 5, y = 10, result;
            // To find which value is greater
            // Using Conditional Operator
            result = x > y ? x : y;
            // To display the result
            Console.WriteLine("Result: " + result);
            Console.WriteLine("<===Example-2===>");
            // To find which value is greater
            // Using Conditional Operator
            result = x < y ? x : y;
            // To display the result
            Console.WriteLine("Result: " + result);
            Console.ReadLine();
        }
    }
}
