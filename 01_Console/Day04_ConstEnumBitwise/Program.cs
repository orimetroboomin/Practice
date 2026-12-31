namespace Day04_ConstEnumBitwise;

class Program
{
    enum JobType
    {
        None,     // 0
        Warrior,  // 1
        Mage,     // 2
        Archer,   // 3
    }

    enum WeaponType : byte
    {
        None,
        Sword,
        Staff,
        Bow,
    }

    [Flags]
    enum StatusEffect : byte
    {
        None = 0,        // 0000
        Poisoned = 1 << 0,   // 0001
        Stunned = 1 << 1,   // 0010
        Snared = 1 << 2,   // 0100
        Cooked = 1 << 3,   // 1000

        AllDebuff = Poisoned | Stunned | Snared | Cooked
    }
    static void Main(string[] args)
    {
        JobType myJob = JobType.Warrior;
        Console.WriteLine($"당신의 직업 : {(int)myJob}. {myJob}");

        // string weapon = myJob switch
        // {
        //     JobType.Warrior => "양손검",
        //     JobType.Archer => "장궁",
        //     JobType.Mage => "지팡이",
        //     _ => "맨손"
        // };
        WeaponType myWeapon = myJob switch
        {
            JobType.Warrior => WeaponType.Sword,
            JobType.Archer => WeaponType.Bow,
            JobType.Mage => WeaponType.Staff,
            _ => WeaponType.None
        };

        Console.WriteLine($"당신의 무기 : {myWeapon}");

        // enum 변환 방법
        // Enum.IsDefined<JobType>(selectedJob); Unity 6.7 부터
        Console.WriteLine("직업을 선택하세요. (Warrior, Mage, Archor 또는 1, 2, 3)");

        Console.WriteLine("[선택가능한 직업 목록]");
        foreach (JobType job in Enum.GetValues(typeof(JobType)))
        {
            if (job == JobType.None) continue;
            Console.Write($"{(int)job}.{job} ");
        }
        Console.WriteLine();

        string inputJob = Console.ReadLine() ?? "";

        if (Enum.TryParse<JobType>(inputJob, true, out JobType selectedJob)
            && Enum.IsDefined(typeof(JobType), selectedJob)
            && selectedJob != JobType.None)
        {
            Console.WriteLine($"선택한 직업 : {selectedJob}");
        }
        else
        {
            Console.WriteLine("존재하지 않는 직업입니다.");
        }
        // 비트 마스크 예시
        int warrirorMask = 0b_0000_0011; // 전사가 사용 할 수 있는 전체 장비 목록
        int sword = 0b_0000_0001;
        int sheild = 0b_0000_0010;
        int bow = 0b_0000_0100;

        int playerMask = sword | bow;

        playerMask ^= sheild;
        playerMask ^= sheild;
        playerMask ^= sheild;
        if ((warrirorMask & sword) != 0)
        {
            Console.WriteLine("전사는 검을 쓸 수 있다.");
        }

        int target = 0b_0101_1010; // 90
        int setBitCount = 0;

        Console.Write($"{target}의 8비트 표현 :");
        for (int bit = 7; bit >= 0; bit--)
        {
            int mask = 1 << bit;
            if ((target & mask) != 0)
            {
                Console.Write("1");
                setBitCount++;
            }
            else
            {
                Console.Write("0");
            }
            if (bit == 4)
            {
                Console.Write("_");
            }
        }
        Console.WriteLine($" (켜진 비트 수 : {setBitCount}개)");

        WeaponType testType1 = WeaponType.Sword;
        StatusEffect testType2 = StatusEffect.None;

        Console.WriteLine($"testType1 = {testType1}, testType2 = {testType2}");

        testType1 = WeaponType.Staff | WeaponType.Bow;
        testType2 = StatusEffect.Poisoned | StatusEffect.Stunned;

        Console.WriteLine($"testType1 = {testType1}, testType2 = {testType2}");
    }
}
