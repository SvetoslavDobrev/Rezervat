namespace ConsoleApp3
{
    internal class Program
    {
        public static int sumNegative { get; private set; }
        public static int sumPositive { get; private set; }
        static void Main(string[] args)
        {
            List<int> list = Console.ReadLine().Split(' ').Select(int.Parse).ToList();
            list.Sort();
            list.Reverse();
            for (int i = 0; i < list.Count; i++) 
                {
                    Console.WriteLine(list[i]);       
                }
             int max = list.Max();
            Console.WriteLine("Max = " + max);
            int sum = list.Sum();
            Console.WriteLine("Sum =" + sum);



        }
    }
}
