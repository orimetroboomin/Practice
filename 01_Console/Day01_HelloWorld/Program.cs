namespace Day01_HelloWorld
{    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine("안녕!");
            //주석 : 실행 파일에 포함이 되지 않음. 다른 개발자의 이해를 돕기 위한 것
            /*
            여러줄 주석
            여러줄 주석
            여러줄 주석
            */
            Console.WriteLine("Hello\n World!");  //이스케이프 문자
            Console.WriteLine("Hello, \"World!\"");  //이스케이프 문자
            Console.WriteLine("Hello \tWorld!");  //이스케이프 문자
            Console.WriteLine("Hello \\World!");  //이스케이프 문자

            Console.ReadKey();
        }
    }
}