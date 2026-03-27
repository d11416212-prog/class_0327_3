namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test std1 = new Test(45, 85);
            Test std2 = new Test(5,5);

            std1.SetMid(88);
            std1.SetFinal(82);

            Console.WriteLine("1:"+std1.GetAvg().ToString());
            Console.WriteLine("2:"+std2.GetAvg().ToString());
        }
    }
}
