using System.Text;

namespace Day02_VariablesAndInput
{
    class Program
    {
        static void Main(string[] args)
        {
            // 자판기
            // 보유 골드(int)와 포션 1개 가격(int)을 입력받아 최대 몇 개 살 수 있는지와 사고 남은 골드를 출력

            int gold = 0;
            int potionValue = 0;
            while(true)
            {    
                Console.WriteLine("Enter current gold.");
                string inputGold = Console.ReadLine();
                bool goldResult = int.TryParse(inputGold, out gold);
                if (goldResult) break;
                Console.WriteLine("Invalid input.");
            }
            while(true)
            {    
                Console.WriteLine("Enter potion value.");
                string inputPotionValue = Console.ReadLine();
                bool potionValueResult = int.TryParse(inputPotionValue, out potionValue);
                if (potionValueResult) break;
                Console.WriteLine("Invalid input.");
            }

            Console.WriteLine($"You can buy {gold/potionValue}. Remaning gold will be {gold%potionValue}.");
        }
    }
}