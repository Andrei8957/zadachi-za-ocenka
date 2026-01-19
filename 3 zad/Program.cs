namespace _3_zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<int> mainStack = new Stack<int>();
            Stack<int> minStack = new Stack<int>();

            while (true)
            {
                string command = Console.ReadLine();

                if (command == "push")
                {
                    int number = int.Parse(Console.ReadLine());
                    mainStack.Push(number);

                    if (minStack.Count == 0 || number <= minStack.Peek())
                    {
                        minStack.Push(number);
                    }
                }
                else if (command == "pop")
                {
                    if (mainStack.Count > 0)
                    {
                        int removed = mainStack.Pop();

                        if (minStack.Count > 0 && removed == minStack.Peek())
                        {
                            minStack.Pop();
                        }
                    }
                }
                else if (command == "min")
                {
                    if (minStack.Count > 0)
                    {
                        Console.WriteLine(minStack.Peek());
                    }
                }
                else if (command == "end")
                {
                    break;
                }
            }
        }
    }
}
