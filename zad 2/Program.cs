namespace zad_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();
            Stack<char> stack = new Stack<char>();
            bool result = true;

            foreach (char c in input)
            {
                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (stack.Count == 0)
                    {
                        result = false;
                        break;
                    }

                    char last = stack.Pop();

                    if (c == ')' && last == '(')
                    {
                    }
                    else if (c == ']' && last == '[')
                    {
                    }
                    else if (c == '}' && last == '{')
                    {
                    }
                    else
                    {
                        result = false;
                        break;
                    }
                }
            }

            if (stack.Count > 0)
            {
                result = false;
            }

            Console.WriteLine(result);
        }
    }
    
}
