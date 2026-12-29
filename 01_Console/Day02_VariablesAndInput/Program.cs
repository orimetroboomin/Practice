using System.Text;

namespace Day02_VariablesAndInput
{
    class Program
    {
        static void Main(string[] args)
        {
            // 캐릭터 상태창 만들기
            // 캐릭터 이름(string), 레벨(int), 현재 경험치(float), 스킬 사용 가능 여부(bool) 변수를 만들고 값 저장 (직접 대입 또는 입력받기)
            // 경험치는 소수점 첫째 자리까지(:F1) 표시되도록 문자열 보간으로 출력
            // 출력 예시: [전사] 홍길동은(는) 12레벨이고 67.5%의 경험치를 가지고 있습니다. (스킬 준비: True)
            Console.WriteLine("Day02");

            string name = "";
            int level = 0;
            float exp = .75f;
            bool canUseSkill = false;

            // 입력처리
            Console.Write("Input character name : ");
            name = Console.ReadLine();

            Console.Write("Input character level : ");
            string inputLevel = Console.ReadLine();
            bool levelResult = int.TryParse(inputLevel, out level);

            Console.Write("Input character exp : ");
            string inputExp = Console.ReadLine();
            bool expResult = float.TryParse(inputExp, out exp);

            Console.Write("can character use Skill (True or False): ");
            string inputSkill = Console.ReadLine();
            bool skillResult = bool.TryParse(inputSkill, out canUseSkill);

            // 상태창 출력
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int[,] top    = { { 3, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 4 } };
            int[,] middle = { { 9, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 10 } };
            int[,] bottom = { { 5, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 6 } };

            Console.WriteLine();
            PrintMap(top);
            Console.WriteLine($" [전사] {name}");
            PrintMap(middle);
            Console.WriteLine($" 레벨 : {level}");
            Console.WriteLine($" 경험치 : {exp:F1}%");
            Console.WriteLine($" 스킬 준비 : {canUseSkill}");
            PrintMap(bottom);

            Console.Write($"[전사] {name}은(는) {level}레벨이고 {exp:F1}%의 경험치를 가지고 있습니다. (스킬 준비: ");
            if (canUseSkill)
            {
                Console.WriteLine("가능)");
            }
            else
            {
                Console.WriteLine("불가능)");
            }

        }
        static void PrintMap(int[,] map)
        {
            for (int y = 0; y < map.GetLength(0); y++)      // 세로(행)
            {
                for (int x = 0; x < map.GetLength(1); x++)  // 가로(열)
                {
                    printWall (map[y, x]);
                }
                Console.WriteLine();
            }
        }
        static void printWall(int wall)
        {
            switch (wall)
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
                case 9: Console.Write("├─"); break; // ㅏ 모양
                case 10:Console.Write("┤ "); break; // ㅓ 모양
                case 11:Console.Write("┼─"); break; // 십자
            }
        }
    }
}