namespace Day04_ConstEnumBitwise;

//직업을 enum으로 만들고 직업 선택에 따라. 설명과, 스터이터스, HP/MP가 다르게 출력이 되도록 만들어보기
class Program
{
    enum JobType
    {
        None,     // 0
        Warrior,  // 1
        Mage,     // 2
        Archer,   // 3
    }

    JobType selectedJob;
    static void Main(string[] args)
    {
        Program jobSelect = new Program();
        jobSelect.Start();
    }

    void Start()
    {
        ShowJob();// 선택가능한 직업 목록 보여주기
        SelectJob(); // 사용자 입력 받아 직업 선택
        PrintJobDescription(); // 선택에 따라 설명 출력
        PrintJobStatus(); // 스테이터스 출력
        PrintHpMp(); // HP/MP 출력
    }

    void ShowJob()
    {
        Console.Write("[선택가능한 직업 목록] : ");
        foreach (JobType job in Enum.GetValues(typeof(JobType)))
        {
            if (job == JobType.None) continue;
            Console.Write($"{(int)job}. {job} ");
        }
        Console.WriteLine();
    }
    void SelectJob()
    {
        while (true)
        {
            Console.Write("직업을 선택하세요. (이름 또는 1~3) ");
            string inputJob = Console.ReadLine() ?? "";
            if (Enum.TryParse<JobType>(inputJob, true, out selectedJob)
                && Enum.IsDefined(typeof(JobType), selectedJob)
                && selectedJob != JobType.None)
            {
                Console.WriteLine($"선택한 직업 : {selectedJob}");
                return;
            }
            Console.WriteLine("존재하지 않는 직업입니다.");
        }
    }

    void PrintJobDescription()
    {
        string jobDescription = selectedJob switch
        {
            JobType.Warrior => "양손검을 사용하며 주로 전위를 맡습니다.",
            JobType.Mage => "지팡이를 사용하는 범위 공격에 특화 딜러입니다.",
            JobType.Archer => "활을 사용하는 원거리 지속 딜러입니다.",
            _ => ""
        };
        Console.WriteLine($"{jobDescription}");
    }
    void PrintJobStatus()
    {
        int str = selectedJob switch
        {
            JobType.Warrior => 10,
            JobType.Mage => 1,
            JobType.Archer => 3,
            _ => 0
        };
        int dex= selectedJob switch
        {
            JobType.Warrior => 2,
            JobType.Mage => 3,
            JobType.Archer => 10,
            _ => 0
        };
        int wis= selectedJob switch
        {
            JobType.Warrior => 1,
            JobType.Mage => 10,
            JobType.Archer => 2,
            _ => 0
        };
        Console.WriteLine($"[근력 : {str}] [기교 : {dex}] [지혜 : {wis}]");
    }
    void PrintHpMp()
    {
        int hp = selectedJob switch
        {
            JobType.Warrior => 200,
            JobType.Mage => 100,
            JobType.Archer => 150,
            _ => 0
        };
        int mp = selectedJob switch
        {
            JobType.Warrior => 100,
            JobType.Mage => 200,
            JobType.Archer => 150,
            _ => 0
        };
        Console.WriteLine($"[체력 : {hp}] [마나 : {mp}]");
    }
}
