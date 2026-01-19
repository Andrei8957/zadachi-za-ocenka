namespace zad_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> queue = new Queue<string>();

            string input;
            while ((input = Console.ReadLine()) != null && input != "")
            {
                queue.Enqueue(input);
            }

            while (queue.Count > 0)
            {
                string name = queue.Dequeue();

                if (name.EndsWith("a"))
                    Console.WriteLine(name + " обслужена");
                else
                    Console.WriteLine(name + " обслужен");
            }
        }
    }
}
