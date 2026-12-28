namespace Day01_HelloWorld
{    
    class Program
    {
        static void Main(string[] args)
        {
            int[,] map =
            {
                { 1, 1, 1, 1, 7, 1, 1, 1, 4 },
                { 0, 0, 0, 0, 2, 0, 0, 0, 2 },
                { 3, 1, 1, 0, 2, 0, 2, 0, 2 },
                { 2, 0, 0, 0, 2, 0, 2, 0, 2 },
                { 2, 0, 2, 0, 2, 0, 2, 0, 2 },
                { 2, 0, 2, 0, 0, 0, 2, 0, 0 },
                { 5, 1, 8, 1, 1, 1, 8, 1, 1 },
            };

            Console.OutputEncoding = System.Text.Encoding.UTF8;

            for (int y = 0; y < map.GetLength(0); y++)      // 세로(행)
            {
                for (int x = 0; x < map.GetLength(1); x++)  // 가로(열)
                {
                    switch (map[y, x])
                    {
                        case 0: Console.Write("  "); break; // 길
                        case 1: Console.Write("──"); break; // 가로벽
                        case 2: Console.Write("│ "); break; // 세로벽
                        case 3: Console.Write("┌─"); break; // 모서리
                        case 4: Console.Write("┐ "); break;
                        case 5: Console.Write("└─"); break;
                        case 6: Console.Write("┘ "); break;
                        case 7: Console.Write("┬─"); break; // 갈림벽
                        case 8: Console.Write("┴─"); break;
                    }
                }
                Console.WriteLine();
            }
        }
    }
}