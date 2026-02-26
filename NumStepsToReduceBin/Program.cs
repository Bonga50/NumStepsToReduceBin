using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumStepsToReduceBin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            ReduceToOne reduceToOne = new ReduceToOne();
            reduceToOne.NumSteps("100100001010010101101000111100100111101111000111111010010001100001000100011001");
            Console.Read();

        }
    }
}
