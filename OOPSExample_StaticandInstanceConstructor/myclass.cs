using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSExample_StaticandInstanceConstructor
{
    internal class myclass
    {
        //instance varibles
        int a;//non static variable 
        static int b;//static variable
        public myclass()//normal constructor or instance constructor
        {//instance constructor is used to assign the data to non static variables
            a = 10;//assign the data to non static variables in normal constructor
            Console.WriteLine("instnace constructor is calling");
        }
        static myclass()//static constructor
        {//static constructor is used to assign the data to static varibales.
            b = 10;//here assign the data to static variable.
            Console.WriteLine("static constructor is calling");
        }
        public void display()
        {//here we are printing the values
            Console.WriteLine("a is:" + a);
            Console.WriteLine("b is:" + b);
        }
    }
}
