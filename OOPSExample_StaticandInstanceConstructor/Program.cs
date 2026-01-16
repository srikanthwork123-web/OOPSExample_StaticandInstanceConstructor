using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSExample_StaticandInstanceConstructor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj1 = new myclass();//this is one object
            obj1.display();//to call the methods in a class by using(objectname.methodname());
            myclass obj2 = new myclass();//this is another object
            obj2.display();//synatx for calling the method:-(objectname.methodname();)
            Console.ReadLine();
        }
    }
}
/*output:

static constructor is calling
instnace constructor is calling
a is:10
b is:10
instnace constructor is calling
a is:10
b is:10

*/