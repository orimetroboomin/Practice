namespace Day01_HelloWorld
{    
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 0; j < i; j++)
                {    
                    Console.Write("*");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
            for (int i = 1; i <= 9; i = i + 2) // 1,3,5,7,9
            {
                // (9 - i) / 2 만큼 띄어쓰기
                for (int j = 0; j < (9 - i) / 2 ; j++)
                {    
                    Console.Write(" ");
                }
                for (int j = 0; j < i; j++)
                {    
                    Console.Write("*");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {    
                    Console.Write(j);
                }
                Console.WriteLine();
            }
        }
    }
}