using System;
using System.Threading;

class Wallet
{
    public string Name { get; private set; }
    public int Bitcoins { get; private set; }

    public Wallet(string name, int bitcoins)
    {
        Name = name;
        Bitcoins = bitcoins;
    }

    public void Debit(int amount)
    {
        Bitcoins -= amount;
        Console.WriteLine($"[Thread Id: {Thread.CurrentThread.ManagedThreadId}, Name: {Thread.CurrentThread.Name}] -> Debit: -{amount}");
    }

    public void Credit(int amount)
    {
        Bitcoins += amount;
        Console.WriteLine($"[Thread Id: {Thread.CurrentThread.ManagedThreadId}, Name: {Thread.CurrentThread.Name}] -> Credit: +{amount}");
    }

    public void RunRandomTransactions()
    {
        int[] amounts = { 10, 20, 30, -20, 10, -10, 30, -10, 40, -20 };

        foreach (var amount in amounts)
        {
            var absValue = Math.Abs(amount);

            if (amount < 0)
                Debit(absValue);
            else
                Credit(absValue);
        }
    }

    public override string ToString()
    {
        return $"[{Name} -> {Bitcoins} Bitcoins]";
    }
}

class Program
{
    static void Main(string[] args)
    {
        // 1. إعداد الخيط الرئيسي
        Thread.CurrentThread.Name = "Main Thread";
        Console.WriteLine($"Current Thread: {Thread.CurrentThread.Name}\n");

        // 2. إنشاء المحفظة
        var wallet = new Wallet("Mustafa", 80);
        Console.WriteLine($"Initial State: {wallet}\n----------------------------------------");

        // 3. إنشاء وتشغيل الخيط الأول T1
        Thread t1 = new Thread(wallet.RunRandomTransactions);
        t1.Name = "T1";
        Console.WriteLine($"After declaration, {t1.Name} state is: {t1.ThreadState}");

        t1.Start();

        // 4. إنشاء وتشغيل الخيط الثاني T2
        Thread t2 = new Thread(new ThreadStart(wallet.RunRandomTransactions));
        t2.Name = "T2";
        t2.Start();

        // 5. الانتظار حتى تنتهي الخيوط من تنفيذ مهامها بالكامل
        t1.Join();
        t2.Join();

        // 6. طباعة الحالة النهائية للمحفظة بعد التزامن
        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"Final State: {wallet}");

        Console.ReadKey();
    }
}