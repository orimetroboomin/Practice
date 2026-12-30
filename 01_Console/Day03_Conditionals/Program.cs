using System.ComponentModel;

namespace Day03_Conditionals
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new();
            int randomInt = random.Next(); // 랜덤 Int
            randomInt = random.Next(1, 7);  // 1 ~ 6

            float randomFloat = random.NextSingle(); // 랜덤 float (.0f ~ .9999999f)
            const float criticalRate = .30f;

            if (randomFloat < criticalRate)
            {
                Console.WriteLine("Critical!");
            }

            string dropItem = DropItem(randomFloat);

            Console.WriteLine($"{dropItem} drop");
            string playerName = "abcde";
            foreach (char ch in playerName)
            {
                Console.WriteLine($"글자 = {ch}");
            }
        }

        static string DropItem(float randomFloat)
        {
            return randomFloat switch
            {
                < .05f => "Legendary",
                < .10f => "Epic",
                < .15f => "Rare",
                < .30f => "Uncommon",
                _ => "Common"
            };
        }

    }
}