using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication.ExtendedProtection.Configuration;
using System.Text;
using System.Threading.Tasks;

namespace constructor_overloading
{
    class consOverloading
    {
        int sid;
        string name;
        string Collegename;
        public consOverloading()
        {
            sid = 1;
            name = "Ravi";
            Collegename = "Narayana";
        }
        public consOverloading(int sid, string name)
        {
            this.sid = sid;
            this.name = name;
            Collegename = "Not Provided";
        }
        public consOverloading(int sid, string name, string Collegename)
        {
            this.sid = sid;
            this.name = name;
            this.Collegename= Collegename;
        }
        public void display()
        {
            Console.WriteLine("Student id :" + sid);
            Console.WriteLine("Student name :" + name);
            Console.WriteLine("Student College name :"+Collegename);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("User defined default costructor called");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine();
            consOverloading stu= new consOverloading();
            stu.display();
            Console.WriteLine("parameteized costructor called with 2 parameters");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine();
            consOverloading stu1=new consOverloading(11,"Rani");
            stu1.display();

            Console.WriteLine("parameteized costructor called with 3 parameters");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine();
            consOverloading stu2 = new consOverloading(15, "Ravali","abc");
            stu2.display();
        }
    }
}
