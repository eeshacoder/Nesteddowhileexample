using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nesteddowhileexample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
        Syntax:-
       ===========
initialization
do
{
Increment /decrement;
}
While (condition);



Note: do while  loop will always be executed at least once, even if the condition is false,
 because the code block is executed before the condition is tested
       */



            int i = 1;//initialization
            do
            {
                int j = 1;//initialization
                do
                {
                    Console.WriteLine(i + " " + j);
                    j++;//Increment
                }
                while (j <= 3);//While (condition);
                i++; //Increment
            }
            while (i <= 3);
            Console.ReadLine();


        }
    }
}
/*
 *output:
 *
 1 1
1 2
1 3
2 1
2 2
2 3
3 1
3 2
3 3


*/