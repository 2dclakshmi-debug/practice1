using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practice1
{
    class increaseCount
    {
        public int instanceCount = 0;
        public static int staticCount = 0;
        public void increment()
        {
            int localCount = 0;
            instanceCount++;
            staticCount++;
            localCount++;
            Console.WriteLine("instance count :" + instanceCount);
            Console.WriteLine("Static count :"+staticCount);
            Console.WriteLine("Local count :"+localCount);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            increaseCount count = new increaseCount();
            count.increment();
            count.increment();
            increaseCount count1 = new increaseCount();
            count1.increment();
            count1.increment();
        }
    }
}
