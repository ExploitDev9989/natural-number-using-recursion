namespace natural_number_using_recursion
{
    internal class Program
    {
        


        static void Main(string[] args)
        {

            naturalNumber(10);
            
        }
        static void naturalNumber(int n)
        {
            {
                if (n == 0)
                    return;
            }
            naturalNumber(n - 1);
            Console.WriteLine(n+" ");
        }
    }
}
