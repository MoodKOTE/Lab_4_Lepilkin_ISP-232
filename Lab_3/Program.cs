using System;

namespace Lab4_Lepilkin_ISP_232
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //int sum = 0;
            //for (int i = 1; i <= 10; i++)
            //{
            //    sum += i;
            //}
            //Console.WriteLine(sum);

            //int i = 10;
            //while (i > 0)
            //{
            //    Console.WriteLine(i);
            //    i--;
            //}

            //int j = -1;
            //do
            //{
            //    Console.WriteLine(j);
            //    j--;
            //}
            //while (j > 0);

            //string h = "Hello World";
            //foreach(var symbol in h)
            //{
            //    Console.WriteLine(symbol);
            //}

            //for (int i = 1; i < 10; i++) { 
            //    for (int j = 1; j < 10; j++)
            //    {
            //        Console.Write($"{i*j} \t");
            //    }
            //    Console.WriteLine();

            //string a = Console.ReadLine();
            //int b = int.Parse(Console.ReadLine());
            //for (;; b++)
            //{
            //    Console.WriteLine(a);
            //}
            //Console.ForegroundColor = ConsoleColor.Red;
            //Console.WriteLine("Введите фразу");
            //while (true)
            //{
            //    string userInput = Console.ReadLine().ToLower();
            //    if (userInput == "выход") break;
            //    Console.WriteLine(userInput);
            //}
            //int number = 10;
            //DayOfWeek day = DayOfWeek.Суббота;
            //Console.WriteLine((int)day);
            //switch (day)
            //{
            //    case DayOfWeek.Суббота:
            //    case DayOfWeek.Воскресенье:
            //        Console.WriteLine("Выходной!");
            //        break;
            //    default:
            //        Console.WriteLine("Будний день!");
            //        break;
            //}
            //enum DayOfWeek {
            //    Понедельник, Вторник, Среда, Четверг, Пятница, Суббота, Воскресенье
            //}
            //int[] number = [12, 13, 14];
            //int[] number2 = { 12, 13, 14 };
            //int[] number3 = new int[] { 12, 13, 14 };
            //int[] number4 = new int[6] {12, 13, 14, 2, 1, 5};
            //int[] number5 = new[] { 12, 13, 14 };
            //foreach (var i in number)
            //{
            //    Console.WriteLine(number);
            //}
            //number[0] = 345;
            //Console.WriteLine(number.Length);
            //Console.WriteLine(number[^1]);
            //dynamic[] text = [3, 4, 4.2, 'd', "text"];
            //object[] text2 = [3, 4, 4.2, 'd', "text"];
            //List<string> people = ["Денис", "Антон", "Богдан"];
            //List<string> people2 = new List<string> { "Денис", "Антон", "Богдан" };
            //Console.WriteLine(people.Count);
            //people.Add("Андрей");
            //people.Clear();
            //people.Insert(0, "");
            //people.Remove("Богдан");
            //people.RemoveAt(0);

            // задание 1
            //string[] items = ["sword", "shield", "potion", "sword", "potion", "potion"];

            // задание 2
            //int[] points = [10, 20, 15, 30, 25];
            //int c = 0;
            //foreach (int score in points)
            //{
            //    c += score;
            //}
            //Console.WriteLine(c);

            // задание 3
            //int[] numbers = [1, 3, 7, 2, 5];
            //int res = numbers[0];
            //for (int i = 1; i < numbers.Length; i++)
            //{
            //    if (numbers[i] > res)
            //    {
            //        res = numbers[i];
            //    }
            //}
            //Console.WriteLine(res);

            // задание 4
            //int[] nums = [1, 2, 3, 4, 5];
            //int ch = 0;
            //int nech = 0;
            //foreach (int num in nums)
            //{
            //    if (num % 2 == 0)
            //    {
            //        ch++;
            //    }
            //    else if(num % 2 == 1 )
            //    {
            //        nech++;
            //    }
            //}
            //Console.WriteLine($"Четные: {ch}");
            //Console.WriteLine($"Нечетные: {nech}");

            // задание 5
            //int[] time = [120, 95, 110, 105, 100];
            //int mintime = time[0];
            //for (int i = 0; i < time.Length; i++)
            //{
            //    if (time[i] < mintime)
            //    {
            //        mintime = time[i];
            //    }
            //}
            //Console.WriteLine(mintime);

            // задание 6
            //string[] win_lose = ["win", "lose", "win", "win", "lose"];
            //int win = 0;
            //int lose = 0;
            //foreach(string i in win_lose)
            //{
            //    if (i == "win")
            //    {
            //        win++;
            //    }
            //    else if (i == "lose")
            //    {
            //        lose++;
            //    }
            //}
            //Console.WriteLine($"Победы: {win}");
            //Console.WriteLine($"Проигрыши: {lose}");

            // задание 7
            //int[] nums = [15, 20, 25, 30, 10];
            //int sum = 0;
            //foreach(int num in nums)
            //{
            //    sum += num;
            //}
            //Console.WriteLine($"{sum / nums.Length}");

            // задание 8
            //string[] inv1 = ["Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка"];
            //foreach (string inv in inv1)
            //{
            //    Console.Write(inv + ' ');
            //}
            //string po = "Кошка";
            //for(int item = 0; item < inv1.Length; item++)
            //{
            //    if (inv1[item] == "Ласточка")
            //    {
            //        inv1[item] = po ;
            //    }

            //}
            //Console.WriteLine();
            //foreach (string inv in inv1)
            //{
            //    Console.Write(inv + ' ');
            //}

            // задание 9
            //string[] party = ["Garrus", "Tali", "Mordin", "Grunt", "Jack"];
            //for(int human = 0; human < party.Length; human++)
            //{
            //    if (party[human] == "Garrus")
            //    {
            //        Console.WriteLine($"Лидер команды: {party[human]}");
            //    }
            //    else if (party[human] == "Tali")
            //    {
            //        Console.WriteLine($"Техник: {party[human]}");
            //    }
            //    else if (party[human] == "Mordin")
            //    {
            //        Console.WriteLine($"Биотик: {party[human]}");
            //    }
            //    else if (party[human] == "Grunt")
            //    {
            //        Console.WriteLine($"Солдат: {party[human]}");
            //    }
            //    else if (party[human] == "Jack")
            //    {
            //        Console.WriteLine($"Поддержка: {party[human]}");
            //    }
            }
        }
    }
}
