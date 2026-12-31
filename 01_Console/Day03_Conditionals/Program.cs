namespace Day03_Conditionals
{
    // 컴퓨터가 1에서 100사이의 랜덤한 숫자 하나 고르기
    // 플레이어가 숫자를 맞출 때까지 반복해서 입력을 받습니다.
    // 숫자가 아니거나 범위를 벗어나면 그냥 재입력
    // 입력한 숫자가 랜덤 숫자보다 작으면 "UP!", 크면 "DOWN!"출력
    // 숫자를 못맞췄을 경우 플레이어는 10~15사이의 데미지를 입는다.
    // 플레이어의 최대 체력은 100.
    // 플레이어의 체력이 남아있을 때 정답을 맞추면 "정답! N번만에 맞췄습니다"라고 출력 후 종료
    // 프레이어의 체력이 0이하가 되면 "게임 오버! 정답은 N이었습니다."라고 출력 후 종료
    class Program
    {
        int playerHP = 100;
        int count = 0;
        bool winCondition = false;
        Random random = new Random();
        int randomNumber;

        public Program()
        {
            randomNumber = random.Next(1, 101);
        }

        static void Main(string[] args)
        {
            Program game = new Program();
            game.Start();
        }

        void Start()
        {
            while (!winCondition && playerHP > 0)
            {
                PlayerGuess();
            }
            Endgame();
        }

        void PlayerGuess()
        {
            Console.Write("숫자를 입력하세요. : ");
            if (!int.TryParse(Console.ReadLine(), out int guessedNumber))
            {
                Console.WriteLine("숫자가 아닙니다.");
                return;
            }
            if (guessedNumber is < 1 or > 100)
            {
                Console.WriteLine("1에서 100 사이가 아닙니다.");
                return;
            }
            count++;
            if (guessedNumber == randomNumber)
            {
                winCondition = true;
                return;
            }
            Console.WriteLine(guessedNumber > randomNumber ? "DOWN!" : "UP!");
            TakeDamage();
        }
        void TakeDamage()
        {
            int damage = random.Next(10, 16);
            playerHP -= damage;
            if (playerHP < 0)
            {
                playerHP = 0;
            }
            Console.WriteLine($"피해량: {damage}, 남은 체력: {playerHP}");
        }
        void Endgame()
        {
            if (playerHP <= 0)
            {
                Console.WriteLine($"게임 오버! 정답은 {randomNumber}이었습니다.");
            }
            else
            {
                Console.WriteLine($"정답! {count}번만에 맞췄습니다.");
            }
        }
    }
}