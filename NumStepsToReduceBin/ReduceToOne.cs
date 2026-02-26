using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumStepsToReduceBin
{
    public class ReduceToOne
    {
        public int NumSteps(string s)
        {

            decimal total = 0;
            for (int i = 0; i < s.Length; i++)
            {
                
                decimal tempSum =  (1UL << (s.Length - i - 1)) * ulong.Parse(s[i].ToString());
                total = total + decimal.Parse(tempSum.ToString());
            }


            //get num steps
            int numsteps = 0;

            while (total>1)
            {
                if (total%2==0)
                {
                    total = total / 2;
                }
                else
                {
                    total++;
                }
                numsteps++;
            }

            return numsteps;    
        }

    }
}
