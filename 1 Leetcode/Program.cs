using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_Leetcode
{
    public class Program
    {
        public static void Main(string[] args)
        {
            
            Solution solution = new Solution();

            
            int[] nums = { 2, 7, 11, 15 };
            int target = 9;

           
            int[] result = solution.TwoSum(nums, target);

           
            if (result != null)
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("null");
            }
        }
    }
}
