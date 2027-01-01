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
        None = 0,
        Bleed = 1 << 0,
        Weakness = 1 << 1,
        Dizzy = 1 << 2,
        Stun = 1 << 3,
    }
    const int MaxHp = 100;
    int playerHp = MaxHp;
    StatusEffect playerStatus = StatusEffect.None;
    int npcHp = MaxHp;
    StatusEffect npcStatus = StatusEffect.None;
    const int Seed = 32993;
    const int MinDamage = 5;
    const int MaxDamage = 15;
    const int BleedDamage = 5;
    const int CriticalChance = 10;
    const int WeaknessChance = 5;
    const int StunChance = 5;
    const int BleedChance = 10;
    const int DizzyChance = 10;

    const int MissChance = 30;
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
            Attack();
            _ = Console.ReadLine();
            if (playerHp > 0 && npcHp > 0)
            {
                EnemyAttack();
                _ = Console.ReadLine();
            }
        }
        PrintBattleStatus();
        if (playerHp > 0) Win();
        else Lose();
    }

    void PrintTurnScreen()
    {
        PrintBattleStatus();
        Console.WriteLine("Enter를 눌러 계속!");
        Console.WriteLine(Divider);
    }

    void PrintBattleStatus()
    {
        Console.Clear();
        Console.WriteLine($"[플레이어] 체력:{playerHp} 상태:{playerStatus}\n[적] 체력:{npcHp} 상태:{npcStatus}");
    }

    void Attack()
    {
        if ((playerStatus & StatusEffect.Bleed) != 0)
        {
            playerHp -= BleedDamage;
            PrintTurnScreen();
            Console.WriteLine($"플레이어 출혈 상태입니다. {BleedDamage} 데미지를 입습니다. (플레이어 체력: {playerHp})");
            if (playerHp <= 0) return;
            _ = Console.ReadLine();
        }
        if ((playerStatus & StatusEffect.Stun) != 0)
        {
            PrintTurnScreen();
            Console.WriteLine("플레이어 기절 상태입니다. 턴을 넘깁니다.");
            ClearPlayerEffect(StatusEffect.Stun);
            return;
        }
        if ((playerStatus & StatusEffect.Dizzy) != 0 && RollDice(MissChance))
        {
            PrintTurnScreen();
            Console.WriteLine("플레이어 공격이 빗나갔습니다!");
            return;
        }

        int damage = random.Next(MinDamage, MaxDamage + 1);
        bool critical = RollDice(CriticalChance);
        if (critical) damage *= 2;

        StatusEffect before = npcStatus;
        AddNpcEffect(WeaknessChance, StatusEffect.Weakness);
        AddNpcEffect(StunChance, StatusEffect.Stun);
        AddNpcEffect(BleedChance, StatusEffect.Bleed);
        AddNpcEffect(DizzyChance, StatusEffect.Dizzy);
        StatusEffect added = npcStatus & ~before;

        damage = ApplyEffects(damage, npcStatus);
        npcHp -= damage;

        PrintTurnScreen();
        Console.Write("플레이어의 공격! ");
        if (critical) Console.Write("Critical! ");
        if (added != StatusEffect.None) Console.Write($"{added}! ");
        Console.WriteLine($"{damage} damage! (적 체력: {npcHp})");
    }

    void EnemyAttack()
    {
        if ((npcStatus & StatusEffect.Bleed) != 0)
        {
            npcHp -= BleedDamage;
            PrintTurnScreen();
            Console.WriteLine($"적 출혈 상태입니다. {BleedDamage} 데미지를 입습니다. (적 체력: {npcHp})");
            if (npcHp <= 0) return;
            _ = Console.ReadLine();
        }
        if ((npcStatus & StatusEffect.Stun) != 0)
        {
            PrintTurnScreen();
            Console.WriteLine("적 기절 상태입니다. 턴을 넘깁니다.");
            ClearNpcEffect(StatusEffect.Stun);
            return;
        }
        if ((npcStatus & StatusEffect.Dizzy) != 0 && RollDice(MissChance))
        {
            PrintTurnScreen();
            Console.WriteLine("적 공격이 빗나갔습니다!");
            return;
        }

        int damage = random.Next(MinDamage, MaxDamage + 1);
        bool critical = RollDice(CriticalChance);
        if (critical) damage *= 2;

        StatusEffect before = playerStatus;
        AddPlayerEffect(WeaknessChance, StatusEffect.Weakness);
        AddPlayerEffect(StunChance, StatusEffect.Stun);
        AddPlayerEffect(BleedChance, StatusEffect.Bleed);
        AddPlayerEffect(DizzyChance, StatusEffect.Dizzy);
        StatusEffect added = playerStatus & ~before;

        damage = ApplyEffects(damage, playerStatus);
        playerHp -= damage;

        PrintTurnScreen();
        Console.Write("적의 공격! ");
        if (critical) Console.Write("Critical! ");
        if (added != StatusEffect.None) Console.Write($"{added}! ");
        Console.WriteLine($"{damage} damage! (플레이어 체력: {playerHp})");
    }

    int ApplyEffects(int damage, StatusEffect target)
    {
        if ((target & StatusEffect.Weakness) != 0)
        {
            damage *= 2;
        }
        return damage;
    }

    void AddNpcEffect(int percent, StatusEffect effect)
    {
        if (RollDice(percent) && (npcStatus & effect) == 0)
        {
            npcStatus |= effect;
        }
    }

    void AddPlayerEffect(int percent, StatusEffect effect)
    {
        if (RollDice(percent) && (playerStatus & effect) == 0)
        {
            playerStatus |= effect;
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
