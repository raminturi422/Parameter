using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parameter
{
    class Myclass
    {
        //formal parameter
        public void MyMethod(int x, int y)//here MyMethod method is called function and x,y are formal parameters
        {
            int c = x + y;
            Console.WriteLine("Addition is: " + c);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Myclass obj = new Myclass();
            Console.ReadLine();
            int x = 100;
            int y = 200;
            obj.MyMethod(x, y);//here x and y are actual parameters and MyMethod is calling function
        }
    }
}
