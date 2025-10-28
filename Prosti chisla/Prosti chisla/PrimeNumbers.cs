using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prosti_chisla
{
    public class PrimeNumbers
    {
        public List<int> FindPrimeNumbers(List<int> imputNums)
        {
            List<int> result = new List<int>();
            for (int i = 0; i < imputNums.Count; i++)
            {
                if (IsPrime(imputNums[i]) == true)
                {
                    result.Add(imputNums[i]);
                }
            }




            return result;
        }
        public bool IsPrime(int num)
        { 
            bool flag = false;
            for (int i = 2; i < num; i++)
            {
                if (num < 0) num = num;
                 
                if (num%i == 0)
                { 
                
                    return flag;
                }
            }
            return true;//Prosto e
        }

    }
}
