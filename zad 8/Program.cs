namespace zad_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string word = Console.ReadLine();

            Stack<char> stack = new Stack<char>();
            Queue<char> queue = new Queue<char>();

            foreach (char c in word)
            {
                stack.Push(c);
                queue.Enqueue(c);
            }

            bool isPalindrome = true;

            while (stack.Count > 0)
            {
                if (stack.Pop() != queue.Dequeue())
                {
                    isPalindrome = false;
                    break;
                }
            }

            if (isPalindrome)
                Console.WriteLine("true");
            else
                Console.WriteLine("false");
        }
    }
}
