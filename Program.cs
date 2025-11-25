namespace lab5_isp231
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SayHello();

            Print("Привет");
            Console.WriteLine("Как тебя зовут?");
            Console.Write("Введите своё имя: ");
            string? name = Console.ReadLine();
            Print($"Твоё имя : {name}");

            Sum(10, 20);
            Console.Write("Введите переменную x: ");
            int x = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите переменную y: ");
            int y = Convert.ToInt32(Console.ReadLine());
            Sum(x, y);

            Person(name: "Александр");
            Person(name: "Иван", age: 30);
            Person(name: "Дмитрий", age: 20, vuz: "МГУ");

            Person(age: 30, name: "Иван");
            Person(vuz: "МГУ", age: 20, name: "Дмитрий");

            Console.WriteLine(GetMessage());
            string message = GetMessage();
            Console.WriteLine(message);
            PrintMessage(GetMessage());

            PrintPerson(name: "Алексей", age: 32);
            PrintPerson(name: "Dunkan", age: 1234);

            Random random = new Random();
            int number = random.Next(0, 100);
            Console.WriteLine($"Случайное число: {number}");
            double randomDouble = random.NextDouble();
            Console.WriteLine($"Случайное число: {randomDouble}");

            ShowWelcomeMessage();
            string currentWeather = GetWeather();
            Console.WriteLine($"Погода на сегодня: {currentWeather}");
            ShowGoodbyeMessage();

            int factorial = Factorial(n: 4);
            int factorial2 = Factorial(n: 5);
            int factorial3 = Factorial(n: 6);
            Console.WriteLine($"Факториал числа 4 = {factorial}");
            Console.WriteLine($"Факториал числа 5 = {factorial2}");
            Console.WriteLine($"Факториал числа 6 = {factorial3}");

            int[] numbers1 = [1, 2, 3];
            int[] numbers2 = [3, 4, 5, 6, 7];
            Compare(numbers1, numbers2);

            int[] numbers3 = [-3, -2, -1, 0, 1, 2, 3];
            int[] numbers4 = [3, -4, 5, -6, 7];
            Console.WriteLine(Sum(numbers3));
            Console.WriteLine(Sum(numbers4));
        }

        static void SayHello()
        {
            Console.WriteLine("Hello");
        }

        static void Print(string message)
        {
            Console.WriteLine(message);
        }

        static void Sum(int x, int y)
        {
            int result = x + y;
            Console.WriteLine($"{x} + {y} = {result}");
        }

        static void Person(string name, int age = 18, string vuz = "BФ ВолГУ")
        {
            Console.WriteLine($"Имя: {name} \nВозраст: {age} \nВуз: {vuz}");
        }

        static string GetMessage()
        {
            return "Hello";
        }

        static void PrintMessage(string message)
        {
            Console.WriteLine(message);
        }

        static void PrintPerson(string name, int age)
        {
            if (age > 120 || age < 1)
            {
                Console.WriteLine("Недопустимый возраст");
                return;
            }
            Console.WriteLine($"Имя: {name} Возраст: {age}");
        }

        static void ShowWelcomeMessage()
        {
            Console.WriteLine("Добро пожаловать в консольный прогноз погоды!");
        }

        static void ShowGoodbyeMessage()
        {
            Console.WriteLine("Спасибо за использование нашего прогноза! Хорошего дня!");
        }

        static string GetWeather()
        {
            string[] weathers = ["Солнечно", "Облачно", "Дождь", "Снег", "Гроза"];
            Random random = new Random();
            int index = random.Next(weathers.Length);
            return weathers[index];
        }

        static int Factorial(int n)
        {
            if (n == 1) return 1;
            return n * Factorial(n: n - 1);
        }

        static void Compare(int[] numbers1, int[] numbers2)
        {
            int numbers1Sum = Sum(numbers1);
            int numbers2Sum = Sum(numbers2);

            if (numbers1Sum > numbers2Sum)
                Console.WriteLine("сумма чисел из массива numbers1 больше");
            else if (numbers1Sum < numbers2Sum)
                Console.WriteLine("сумма чисел из массива numbers2 больше");
            else
                Console.WriteLine("суммы чисел обоих массивов равны");
        }

        static int Sum(int[] numbers)
        {
            int limit = 0;
            int result = 0;

            foreach (int number in numbers)
            {
                if (IsPassed(number, lim: limit))
                    result += number;
            }

            return result;

            static bool IsPassed(int number, int lim)
            {
                return number > lim;
            }
        }
    }
}