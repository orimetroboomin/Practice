namespace Day04_ConstEnumBitwise;
// HP는 100으로 시작
// 공격을 할 때 상대방에게 5~15의 데미지를 준다.
// 10%의 확률로 크리티컬이 발생해 2배의 데미지를 준다.
// 상대방의 HP가 0 이하가 되면 승리한다.
// 공격을 받았을 때 5% 확률로 "Weakness"상태 이상에 걸리고 상태이상이 걸린 상태에서 데미지를 입으면 2배로 데미지를 입는다.
// 추가 상태이상 Dizzy : 이 상태이상이 있으면 30퍼 확률로 공격이 빗나감
// 추가 상태이상 Bleed : 이 상태이상이 있으면 공격마다 5 데미지를 입음
// 추가 상태이상 Stun : 이 상태이상이 있으면 턴을 한번 넘김
class Program

{
    [Flags]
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
    const int MinDamage = 5;
    const int MaxDamage = 15;
    const string Divider = "-----------------------";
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
            Console.WriteLine(Divider);
            Console.WriteLine("\nEnter any key to attack!\n");
            _ = Console.ReadLine();
            Console.WriteLine(Divider);
            Attack();
            if (npcHp > 0) EnemyAttack();
            Console.WriteLine(Divider);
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
        if ((playerStatus & StatusEffect.Stun) != 0)
        {
            Console.WriteLine("기절 상태입니다. 턴을 넘깁니다.");
            ClearPlayerEffect(StatusEffect.Stun);
            return;
        }
        Console.Write("플레이어의 공격! ");
        int damage = random.Next(MinDamage, MaxDamage + 1);
        if (RollDice(10))
        {
            Console.Write("Critical! ");
            damage *= 2;
        }
        AddNpcEffect(5, StatusEffect.Weakness);
        AddNpcEffect(5, StatusEffect.Stun);
        AddNpcEffect(10, StatusEffect.Bleed);
        AddNpcEffect(10, StatusEffect.Dizzy);
        if ((npcStatus & StatusEffect.Weakness) != 0)
        {
            damage *= 2;
        }
        if ((npcStatus & StatusEffect.Bleed) != 0)
        {
            damage += 5;
        }
        if ((playerStatus & StatusEffect.Dizzy) != 0 && RollDice(30))
        {
            damage = 0;
            Console.Write("Missed! ");
        }
        npcHp -= damage;
        Console.WriteLine($"{damage} damage!");
    }

    void EnemyAttack()
    {
        if ((npcStatus & StatusEffect.Stun) != 0)
        {
            Console.WriteLine("기절 상태입니다. 턴을 넘깁니다.");
            ClearNpcEffect(StatusEffect.Stun);
            return;
        }
        Console.Write("적의 공격! ");
        int damage = random.Next(5, 16);
        if (RollDice(10))
        {
            Console.Write("Critical! ");
            damage *= 2;
        }
        AddPlayerEffect(5, StatusEffect.Weakness);
        AddPlayerEffect(5, StatusEffect.Stun);
        AddPlayerEffect(10, StatusEffect.Bleed);
        AddPlayerEffect(10, StatusEffect.Dizzy);
        if ((playerStatus & StatusEffect.Weakness) != 0)
        {
            damage *= 2;
        }
        if ((playerStatus & StatusEffect.Bleed) != 0)
        {
            damage += 5;
        }
        if ((npcStatus & StatusEffect.Dizzy) != 0 && RollDice(30))
        {
            damage = 0;
            Console.Write("Missed! ");
        }
        playerHp -= damage;
        Console.WriteLine($"{damage} damage!");
    }

    void AddNpcEffect(int percent, StatusEffect effect)
    {
        if (RollDice(percent) && (npcStatus & effect) == 0)
        {
            npcStatus |= effect;
            Console.Write($"{effect}! ");
        }
    }

    void AddPlayerEffect(int percent, StatusEffect effect)
    {
        if (RollDice(percent) && (playerStatus & effect) == 0)
        {
            playerStatus |= effect;
            Console.Write($"{effect}! ");
        }
    }
    void ClearNpcEffect(StatusEffect effect)
    {
        if ((npcStatus & effect) != 0)
        {
            npcStatus &= ~effect;
        }
    }

    void ClearPlayerEffect(StatusEffect effect)
    {
        if ((playerStatus & effect) != 0)
        {
            playerStatus &= ~effect;
        }
    }

    bool RollDice(int percent)
    {
        return random.Next(0,100) < percent;
    }

    void Win()
    {
        Console.WriteLine("승리했습니다!");
    }
    void Lose()
    {
        Console.WriteLine("패배했습니다...");
    }
}
