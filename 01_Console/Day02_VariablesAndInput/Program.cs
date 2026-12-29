using System.Text;

namespace Day02_VariablesAndInput
{
    class Program
    {
        static void Main(string[] args)
        {
            // RPG 데미지 & HP 비율 계산기
            // 플레이어 공격력(int), 몬스터 방어력(int), 몬스터 최대 HP(int)를 입력받기
            // 기본 데미지 = 공격력 - 방어력
            // 치명타 데미지 = 기본 데미지 * 1.5f (float로 계산)
            // 치명타 공격을 1회 맞은 뒤 몬스터의 남은 HP와 남은 HP 비율(%)을 계산해 소수점 둘째 자리(:F2)까지 출력
            // 💡 정수 나눗셈(남은HP / 최대HP)이 0이 되지 않도록 실수 나눗셈 주의!
    

            int atk = 0;
            int def = 0;
            int hp = 0;
            Console.Write("Input player ATK : ");
            string inputAtk = Console.ReadLine();
            bool atkResult = int.TryParse(inputAtk, out atk );
            if (atk < 0)
            {
                atk = 0;
                Console.WriteLine("ATK cannot be less than 0. Defaulting to minimum ATK of 0.");
            } 

            Console.Write("Input monster DEF : ");
            string inputDef = Console.ReadLine();
            bool defResult = int.TryParse(inputDef, out def );
            if (def < 0)
            {
                def = 0;
                Console.WriteLine("DEF cannot be less than 0. Defaulting to minimum DEF of 0.");
            } 

            Console.Write("Input monster HP : ");
            string inputHp = Console.ReadLine();
            bool hpResult = int.TryParse(inputHp, out hp );

            if (hp <= 0)
            {
                hp = 1;
                Console.WriteLine("HP cannot be less than 1. Defaulting to minimum HP of 1.");
            }

            int basicDamage = atk - def;

            float criticalDamage = basicDamage * 1.5f;
            float remainingHp = hp - criticalDamage;
            if (remainingHp <= 0)
            {
                Console.WriteLine($"Critical Hit! Monster Slayed.");
                Environment.Exit(0);
            }
            float hpRatio = remainingHp/hp*100;
            Console.WriteLine($"Critical Hit! ({remainingHp}/{hp}) {hpRatio:F2}%");   
        }
    }
}