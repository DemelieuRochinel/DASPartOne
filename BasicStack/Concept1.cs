using System;
using System.Collections.Generic;
namespace DSAInterview
{
    public class Concept1
    {
        Stack<int> number = new Stack<int>();

        public void TotalNumber()
        {
            number.Push(1);
            number.Push(2);
            number.Push(3);
            number.Push(4);

            while(number.Count > 0)
            {
                // return number.Pop();
                System.Console.WriteLine(number.Pop());
            }

            // return -1;
         
        }

    }
    
}