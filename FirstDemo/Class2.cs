using System;
using System.Collections.Generic;
using System.Text;

namespace FirstDemo3
{
    internal class Class2
    {
       

            public void Even()
            {
                Console.WriteLine("Enter a number:");
                int num = Convert.ToInt32(Console.ReadLine());
                if (num % 2 == 0)
                {
                    Console.WriteLine("EVEN NUMBER");
                }
                else
                {
                    Console.WriteLine("ODD NUMBER");
                }
            }
          
        }
    }



