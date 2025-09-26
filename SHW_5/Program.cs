using System.Diagnostics.Metrics;
using System.Net.Sockets;
namespace SHW_5;
class Program
{
    static object locker = new object();
    public static int turn = 0;
    static void Main()
    {
        //1

        //Thread threadodds = new Thread(delegate ()
        //{
        //    for (int i = 0; i <= 20; i+=2)
        //    {
        //        Monitor.Enter(locker);
        //        try
        //        {
        //            while(turn != 0) Monitor.Wait(locker);
        //            Console.WriteLine($"Stream 1: {i}");
        //            turn = 1;
        //            Monitor.Pulse(locker);
        //        }
        //        finally
        //        {
        //            Monitor.Exit(locker);
        //        }
        //    }
        //});
        //Thread threadeven = new Thread(delegate ()
        //{
        //    for (int i = 1; i < 20; i+=2)
        //    {
        //        Monitor.Enter(locker);
        //        try
        //        {
        //            while(turn != 1) Monitor.Wait(locker);
        //            Console.WriteLine($"Stream 2: {i}");
        //            turn = 0;
        //            Monitor.Pulse(locker);
        //        }
        //        finally
        //        {
        //            Monitor.Exit(locker);
        //        }
        //    }
        //});
        //threadodds.Start();
        //threadeven.Start();
        //threadeven.Join();
        //threadodds.Join();
        //.
        //2
        Console.WriteLine();
        //new Thread(() => { while (true) { Console.Write("."); Thread.Sleep(500); } }).Start();

        //for (int i = 0; i < 10; i++)
        //{
        //    Console.WriteLine("Main working....");
        //    Thread.Sleep(700);
        //}

        //3

        //Thread t1 = new Thread(() =>
        //{
        //    for (int i = 0; i < 1000; i++)
        //    {
        //        lock (locker)
        //        {
        //            Counter.Count++;
        //        }
        //        Console.WriteLine("Stream 1");
        //    }
        //});
        //Thread t2 = new Thread(() =>
        //{
        //    for (int i = 0; i < 1000; i++)
        //    {
        //        lock (locker)
        //        {
        //            Counter.Count++;
        //        }
        //        Console.WriteLine("Stream 2");
        //    }
        //});

        //t1.Start();
        //t2.Start();

        //t1.Join();
        //t2.Join();

        //Console.WriteLine("Result : " + Counter.Count);
    }
}
