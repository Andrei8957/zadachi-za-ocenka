namespace zad4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();

            if (input == "undo")
            {
                if (stack.Count > 0)
                {
                    stack.Pop();
                }
            }
            else if (input == "print")
            {
                foreach (string line in stack)
                {
                    Console.WriteLine(line);
                }
            }
            else if (input == "end")
            {
                break;
            }
            else
            {
                stack.Push(input);
            }
        }
    }
}
