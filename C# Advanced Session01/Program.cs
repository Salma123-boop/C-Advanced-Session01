using System;

namespace C__Advanced_Session01
{
    class Program
    {
        static void Main(string[] args)
        {
            var container = new Container<string>();
            container.Add("Hello Generics");
            Console.WriteLine($"Container: {container.Get()}");

            var pair = new Pair<int, string>(1, "One");
            Console.WriteLine($"Pair: {pair.Key} - {pair.Value}");

            int a = 5, b = 10;
            Helper.Swap(ref a, ref b);
            Console.WriteLine($"Swapped: a={a}, b={b}");

            Console.WriteLine($"Max: {Helper.FindMax(10, 20)}");

            var safeList = new SafeList<int>();
            safeList.Add(100);
            Console.WriteLine($"Valid index: {safeList.Get(0)}");
            Console.WriteLine($"Invalid index: {safeList.Get(5)}");

            Counter<int>.Count = 1;
            Counter<string>.Count = 5;
            Console.WriteLine($"Counter<int>: {Counter<int>.Count}, Counter<string>: {Counter<string>.Count}");

            var cache = new Cache<string, string>();
            cache.Add("token", "abc123", TimeSpan.FromSeconds(2));
            Console.WriteLine($"Contains token: {cache.Contains("token")}");
            Console.WriteLine($"Token value: {cache.Get("token")}");
        }
    }
}