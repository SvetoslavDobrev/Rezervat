namespace Stack.Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
         Stack<string> st = new Stack<string>();
            st.Push("Ivan");
            st.Push("Valentin");
            st.Push("Nikola");
            Console.WriteLine("Top element:"+ st.Peek());
            Console.WriteLine();
            while (st.Count > 0) 
            {
                 string element = st.Pop();
                Console.WriteLine(element);  
            }
        }
    }
}
