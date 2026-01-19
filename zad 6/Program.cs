namespace zad_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] children = Console.ReadLine().Split();
            int N = int.Parse(Console.ReadLine());

            Queue<string> queue = new Queue<string>(children);

            while (queue.Count > 1)
            {
                for (int i = 1; i < N; i++)
                {
                    queue.Enqueue(queue.Dequeue());
                }
                queue.Dequeue();
            }

            Console.WriteLine("Последното дете е: " + queue.Peek());
        }
    }
}
