namespace Day04_ConstEnumBitwise;
// 캐릭터 상태 이상 매니저
// [1] 상태 추가  [2] 상태 해제  [3] 상태 토글  [4] 전체 초기화  [0] 종료
// 위 메뉴에 따라 동작처리
class Program
{
    [Flags]
    enum StatusEffect : byte
    {
        None = 0,        // 0000
        Poison = 1 << 0,   // 0001
        Stun = 1 << 1,   // 0010
        Bleed = 1 << 2,   // 0100
        Blind = 1 << 3,   // 1000
    }
    const string EffectMenu = "[1] Poison [2] Stun [3] Bleed [4] Blind [0] 모드 종료";
    StatusEffect currentStatus = StatusEffect.None;
    static void Main(string[] args)
    {
        Program debuffManager = new Program();
        debuffManager.Start();
    }

    void Start()
    {
        while (true)
        {
            switch (ReadMenu("[1] 추가 모드 [2] 해제 모드  [3] 토글 모드  [4] 전체 초기화  [0] 프로그램 종료"))
            {
                case "0": return;
                case "1": AddDebuff(); break;
                case "2": RemoveDebuff(); break;
                case "3": ToggleDebuff(); break;
                case "4": RemoveAllDebuff(); break;
            }
        }
    }

    string ReadMenu(string menu)
    {
        while (true)
        {
            Console.WriteLine(menu);
            Console.WriteLine($"{currentStatus}");
            string playerInput = Console.ReadLine() ?? "";
            if (playerInput is "0" or "1" or "2" or "3" or "4") return playerInput;
            Console.WriteLine("올바른 입력이 아닙니다.");
        }
    }

    StatusEffect ToEffect(string input)
    {
        return input switch
        {
            "1" => StatusEffect.Poison,
            "2" => StatusEffect.Stun,
            "3" => StatusEffect.Bleed,
            "4" => StatusEffect.Blind,
            _ => StatusEffect.None
        };
    }

    void AddDebuff()
    {
        while (true)
        {
            string input = ReadMenu(EffectMenu);
            if (input == "0") return;
            currentStatus |= ToEffect(input);
        }
    }

    void RemoveDebuff()
    {
        while (true)
        {
            string input = ReadMenu(EffectMenu);
            if (input == "0") return;
            currentStatus &= ~ToEffect(input);
        }
    }

    void ToggleDebuff()
    {
        while (true)
        {
            string input = ReadMenu(EffectMenu);
            if (input == "0") return;
            currentStatus ^= ToEffect(input);
        }
    }

    void RemoveAllDebuff()
    {
        currentStatus = StatusEffect.None;
    }
}
