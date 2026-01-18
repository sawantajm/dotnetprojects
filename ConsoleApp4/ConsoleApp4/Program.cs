namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Program p = new Program();

            int result =p.add(1, 30);
            float result1= p.add(12, 23.1f);

            Console.WriteLine(result1);
            Console.WriteLine(result);
        }

        public int add(int x, int y)
        {
           return x + y;
        }
        public float add( int a, float b)
        {
            return a + b;
        }
    }
}
