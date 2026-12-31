namespace Day04_ConstEnumBitwise;
// HP는 100으로 시작
// 공격을 할 때 상대방에게 5~15의 데미지를 준다.
// 10%의 확률로 크리티컬이 발생해 2배의 데미지를 준다.
// 상대방의 HP가 0 이하가 되면 승리한다.
// 공격을 받았을 때 5% 확률로 "Weakness"상태 이상에 걸리고 상태이상이 걸린 상태에서 데미지를 입으면 2배로 데미지를 입는다.
// 추가 상태이상을 하나 이상 만들어보기
class Program

{
    enum StatusEffect : byte
    {
        None = 0,        // 0000
        Bleed = 1 << 0,   // 0001
        Weakness = 1 << 1,   // 0010
        Dizzy = 1 << 2,   // 0100
        Stun = 1 << 3,   // 1000
    }
    const int MaxHp = 100;
    int playerHp = MaxHp;
    StatusEffect playerStatus = StatusEffect.None;
    int npcHp = MaxHp;
    StatusEffect npcStatus = StatusEffect.None;
    const int Seed = 67;
    Random random = new Random(Seed);

    static void Main(string[] args)
    {
        Program turnBasedCombat = new Program();
        turnBasedCombat.Start();
    }

    void Start()
    {
        while (playerHp > 0 && npcHp > 0)
        {
            PrintBattleStatus();// 게임 진행 현재 적과 나의 체력 상태이상 보여줌
            Console.WriteLine("Enter any key to attack!");
            _ = Console.ReadLine();
            Attack();
        }
        if (playerHp > 0) Win();
        else Lose();
    }
    void PrintBattleStatus()
    {
        Console.WriteLine($"[플레이어] 체력:{playerHp} 상태:{playerStatus}\n[적] 체력:{npcHp} 상태:{npcStatus}");
    }

    void Attack()
    {
        int damage = random.Next(10, 16);
        if (RollDice(10))
        {
            Console.Write("Critical! ");
            damage *= 2;
        }
        if (RollDice(5) && (npcStatus & StatusEffect.Weakness) == 0)
        {
            npcStatus |= StatusEffect.Weakness;
            Console.Write("Weakness! ");
        }
        if ((npcStatus & StatusEffect.Weakness) != 0)
        {
            damage *= 2;
        }
        npcHp -= damage;
        Console.WriteLine($"{damage} damage!");
    }

    bool RollDice(int percent)
    {
        return random.Next(0,100) < percent;
    }

    void Win()
    {

    }
    void Lose()
    {

    }
}
