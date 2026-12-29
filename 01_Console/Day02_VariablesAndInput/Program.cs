using System.Text;

namespace Day02_VariablesAndInput
{
    class Program
    {
        static void Main(string[] args)
        {
            // 시간 변환기
            // 총 초(예: 3665)를 정수로 입력받아 01시간 01분 05초 형태로 변환해 출력 (/와 % 연산자, :D2 서식 활용)

            int initialSecond = 0;
            const int Minute = 60;
            const int Hour = 3600;
            while(true)
            {    
                Console.Write("Input seconds : ");
                string inputSecond = Console.ReadLine();
                bool secondsResult = int.TryParse(inputSecond, out initialSecond);
                if (secondsResult) break;
                Console.WriteLine("Invalid input.");
            }

            int hour = initialSecond / Hour;
            int minute = (initialSecond % Hour) / Minute;
            int second = (initialSecond % Hour) % Minute;

            Console.WriteLine($"{hour:D2}:{minute:D2}:{second:D2}");
        }
    }
}