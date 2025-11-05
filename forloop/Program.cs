using System;
namespace demo
{
    internal class  Program
    {
        static void Main(string[] args)
        {
            int i = 1;
            int sum = 0;
            for(i=0;i<=5;i++)
            {
                sum += i;
            }
            Console.WriteLine("sum of first five positive integers is:" + sum);
        }
    }
}
