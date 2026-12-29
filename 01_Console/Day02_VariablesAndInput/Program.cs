using System.Text;

namespace Day02_VariablesAndInput
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Day02");

            int level; // 선언 : int 타입으로 level 이라는 이름의 변수를 만들었다.
            level = 1; // 대입 : level이라는 변수에 값을 넣었다.

            int hp = 100; // 초기화 : 선언과 동시에 값을 대입.
            int mp = 20;

            float exp = .75f;
            int gold = 123456789;
            gold = 123_456_789; //언더바 숫자에 끼워도 없는 취급.

            string name = "요이";

            // int mp;
            // Console.WriteLine($"마나 : {mp}"); 초기화 하지 않은 변수는 사용 불가

            // camelCase 소문자 시작, 새 단어는 첫글자 대문자.
            // playerHP, moveSpeed, isDead
            // PascalCase : 대문자 시작, 새 단어는 첫글자 대문자.
            // MoveFoarward, TurnLeft, FireBullet

            // 데이터 타입
            // 변수의 크기와 담을 수 있는 데이터의 종류를 결정하는 틀
            // ex) int, float, bool, string

            // int : 정수형, 약 -21억 ~ +21억 (32비트)
            // int number = 4000000000; <- 범위가 벗어나면 컴파일 에러가 뜬다.

            // float : 실수형, 32비트. 
            // 부동소수점의 한계 :  기본적으로 오차가 있음. (약 7자리까지는 유효)
            // 0.1f + 0.2f != 0.3f 
            // f 꼭 붙일 것. 안 붙이면 더블

            // bool : True of False.
            // 변수 이름 앞에 is, can, has 등을 많이 붙여 사용

            // string : 문자열. 여러개의 글자 저장. 불변 타입 (수정이 불가능한 타입).
            // string name = "요이";
            // name = "엄"; 내부적으로 메무리를 고쳐쓰는게 아니라 새로운 메모리를 잡고 거기에 넣음.
            // name = "아 예?" + "줴줴이야" 매번 새로운 메모리를 잡는다. 가비지 많이 나옴. 조심

            // var 키워드 : 오른쪽의 값을 보고 컴파일러가 컴파일 타임에 자동으로 타입을 추론. 걍 쓰지 마셈
            // var strength = 10; 선언과 동시에 초기화 필수
            // var dex; dex = 20; <- 엄
            
            // 값타임(Value Type)과 참조타입(Reference Type)
            // 값타입 = 구조체 = 스택에 저장
            // 참조타입 = 클래스 = 힙에 저장

            // 안좋은 예시. 가독성 나쁨, 임시문자열 많이 생성됨 = 가비지 많이 나옴
            Console.WriteLine("이름 : " + name + ", 레벨 : " + level); 

            // C printf와 유사한 방식
            Console.WriteLine("이름 : {0}, 레벨 : {1}", name, level);

            // 문자열 보간 방식, 이거 쓰셈
            Console.WriteLine($"이름 : {name}, 레벨 : {level}");
            Console.WriteLine($"이름 : {name}, 레벨 : {level}, 경험치 : {exp}");
            Console.WriteLine($"이름 : {name}, 레벨 : {level}, 경험치 : {exp:F1}");
            Console.WriteLine($"이름 : {name}, 레벨 : {level}, 경험치 : {exp:F5}");
            Console.WriteLine($"이름 : {name}, 레벨 : {level}, 경험치 : {exp}, 골드 : {gold:N0}");

            int number = 123;
            Console.WriteLine($"Number : {number:D5}");

            string path = "C:\\Test\\a.txt";
            path = @"C:\Test\a.txt"; // 쌍따옴표 앞에 @붙으면 문자열은 무조건 폴더경로
            path = @$"C:\Test\{name}"; // 동시에 쓰면 이런것도 됨

            // 입력처리
            Console.Write("Input your name : ");
            string inputName = Console.ReadLine();
            Console.WriteLine($"Welcome, {inputName}.");

            // 문자열 파싱
            int age = 0;
            Console.Write("Input your age : ");
            string inputAge = Console.ReadLine();
            // age = int.Parse(inputAge); 매우 위험함
            bool result = int.TryParse(inputAge, out age);
            Console.WriteLine($"Your age is : {age}");

            // 산술연산자 (+-*/%)
            int a = 10;
            int b = 3;
            Console.WriteLine($"a + b = {a+b}"); // 13
            Console.WriteLine($"a - b = {a-b}"); // 7
            Console.WriteLine($"a * b = {a*b}"); // 30  
            Console.WriteLine($"a / b = {a/b}"); // 3
            Console.WriteLine($"a % b = {a%b}"); // 1 (특정 구간 반복할 때 많이씀)

            // 대입연산자 (=)

            // 산술대입연산자
            a += b; // a = a + b
            a -= b; // a = a - b
            a *= b; // a = a * b
            a /= b; // a = a / b
            a %= b; // a = a % b

            // 증강 연산자
            a++; ++a; // 웬만하면 단독으로 사용, 다른식과 안섞는게 좋음.
            b--;

            // 브레이크 포인트 (F9 토글 형식)
            // 브레이크 포인트 우클릭시 특정 조건 만족시에만 멈추게 할 수도 있다.
            for(int i = 0; i <= 10; i++)
            {
               Console.WriteLine($"i = {i}");
            }

            int[,] map =
            {
                { 3, 1, 1, 1, 1, 1, 1, 1, 4 },
                { 2, 0, 0, 0, 0, 0, 0, 0, 2 },
                { 9, 1, 1, 1, 1, 1, 1, 1, 10 },
                { 2, 0, 0, 0, 0, 0, 0, 0, 2 },
                { 5, 1, 1, 1, 1, 1, 1, 1, 6 },
            };

            Console.OutputEncoding = System.Text.Encoding.UTF8;
            PrintMap(map);

            Test myTest = new();
            myTest.TestFunction();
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