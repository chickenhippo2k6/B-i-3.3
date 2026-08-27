using System;

class Program
{
    static bool IsPrime(int n)
    {
        if (n < 2)
            return false;

        for (int i = 2; i * i <= n; i++)
        {
            if (n % i == 0)
                return false;
        }

        return true;
    }

    static bool IsPerfectNumber(int n)
    {
        if (n <= 1)
            return false;

        int sum = 1;

        for (int i = 2; i <= n / 2; i++)
        {
            if (n % i == 0)
                sum += i;
        }

        return sum == n;
    }

    static void Main()
    {
        int N = int.Parse(Console.ReadLine());

        if (IsPrime(N))
            Console.WriteLine(N + " la So nguyen to!");
        else
            Console.WriteLine(N + " KHONG la So nguyen to.");

        if (IsPerfectNumber(N))
            Console.WriteLine(N + " la So hoan hao!");
        else
            Console.WriteLine(N + " KHONG la So hoan hao.");

        Console.Write("Day Fibonacci " + N + " so: ");

        int a = 0;
        int b = 1;

        for (int i = 0; i < N; i++)
        {
            Console.Write(a);

            if (i < N - 1)
                Console.Write(", ");

            int temp = a + b;
            a = b;
            b = temp;
        }
    }
}
