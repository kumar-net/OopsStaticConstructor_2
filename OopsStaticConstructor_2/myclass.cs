using System;
using System.Collections.Generic;
using System.Text;

namespace OopsStaticConstructor_2
{
    internal class myclass
    {
        
            public int a;
            public static int b;

            public myclass(int c)
            {//then the control will come to nonstatic constructor
                a = c;
                Console.WriteLine("Non static constructor is calling");
            }
            static myclass()
            {//the control will shift to the static constructor and it will excute the static vaiables first
             //and once static variable value assigned it will be same for all the other objects
                b = 20;
                Console.WriteLine("Static constructor is calling");
            }
            public void displaydata()
            {
                Console.WriteLine("The value of a is " + a);
                Console.WriteLine("The value of b is " + b);
            }
        }
       
    }
