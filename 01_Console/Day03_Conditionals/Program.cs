using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Day03_Conditionals
{
    // 플레이어가 1.가위 2.바위 3.보 중 하나를 숫자로 입력합니다.
    // 숫자가 아니거나 범위를 벗어나면 재입력
    // 컴퓨터는 랜덤으로 하나를 냅니다.
    // 매 판 서로 낸 것과 "승리!", "패배!", "무승부!"를 출력
    // 먼저 3승 한 쪽이 최종 승리, 무승부는 세지 않습니다.
    // 끝나면 "최종 승리! 3승 N패 N무"처럼 전적을 출력 후 종료
    class Program
    {
        Random random = new Random();
        int playerInput = 0;
        int playerWinCount = 0;
        int npcInput = 0;
        int npcWinCount = 0;

        int drawCount = 0;

        const int scissors = 1;
        const int rock = 2;
        const int paper = 3;

        static void Main(string[] args)
        {
            Program game = new Program();
            game.Start();
        }

        void Start()
        {
            while (playerWinCount < 3 && npcWinCount < 3)
            {
                playerInput = GetPlayerInput(); // get player input
                npcInput = GetNpcInput(); // get npc input
                printInput(playerInput, npcInput);
                WhoWon(playerInput, npcInput); // check who won, score update, print decision
            }
            string result = playerWinCount > npcWinCount ? "승리" : "패배";
            Console.WriteLine($"최종 {result}! {playerWinCount}승 {npcWinCount}패 {drawCount}무"); // print final result
        }
        int GetPlayerInput()
        {
            while (true)
            {
                Console.WriteLine("1.가위 2.바위 3.보 : ");
                _ = int.TryParse(Console.ReadLine(), out int playerInput);
                if (playerInput is 1 or 2 or 3) return playerInput;
                Console.WriteLine("잘못된 입력입니다.");
            }
        }
        int GetNpcInput()
        {
            int npcInput = random.Next(1, 4);
            return npcInput;
        }

        void WhoWon(int player, int npc)
        {
            // draw
            if (player == npc)
            {
                Console.WriteLine("무승부!");
                drawCount++;
                return;
            }
            // player win
            if ((player == rock && npc == scissors) ||
                (player == scissors && npc == paper) ||
                (player == paper && npc == rock))
            {
                Console.WriteLine("승리!");
                playerWinCount++;
                return;
            }
            // npc win
            Console.WriteLine("패배!");
            npcWinCount++;
        }

        void printInput(int player, int npc)
        {
            string playerHand = inputToHand(player);
            string npcHand = inputToHand(npc);
            Console.WriteLine($"나: {playerHand}, 컴퓨터 {npcHand}");
        }

        string inputToHand(int input)
        {
            return input switch
            {
                rock => "바위",
                paper => "보",
                scissors => "가위",
                _ => "잘못된 값"
            };
        }
    }
}