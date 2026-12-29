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
        }
    }
}