using System.Text;

namespace Day02_VariablesAndInput
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Day02 Self-introduction");

            string name = "";
            int age = 0;
            string address = "";

            Console.Write("Input name : ");
            string inputName = Console.ReadLine();

            Console.Write("Input age : ");
            string inputAge = Console.ReadLine();
            bool result = int.TryParse(inputAge, out age);

            Console.Write("Input city : ");
            string inputAddress = Console.ReadLine();

            Console.WriteLine($"My name is {inputName} from {inputAddress}. I'm {age} y/o and 'll be turning {age + 1} next year.");
        }
    }
}