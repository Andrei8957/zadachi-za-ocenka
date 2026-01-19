namespace zad_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<(string, int)> printQueue = new Queue<(string, int)>();

           
            string input;
            while ((input = Console.ReadLine()) != null && input != "")
            {
                string[] parts = input.Split();
                string name = parts[0];
                int pages = int.Parse(parts[1]);
                printQueue.Enqueue((name, pages));
            }
            while (printQueue.Count > 0)
            {
                var doc = printQueue.Dequeue();
                Stack<int> pagesStack = new Stack<int>();

                for (int i = 1; i <= doc.Item2; i++)
                {
                    pagesStack.Push(i);
                }

                Console.WriteLine(doc.Item1 + ":");

                while (pagesStack.Count > 0)
                {
                    Console.WriteLine("Страница " + pagesStack.Pop());
                }

                Console.WriteLine("Готово\n");
            }
        }
    }
}
