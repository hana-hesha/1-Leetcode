using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_Leetcode
{
    public class Solution
    {
        public int[] TwoSum(int[] nums, int target)
        {
            var numMap = new Dictionary<int, int>();
            for (int i = 0; i < nums.Length; ++i)
            {
                int currentNum = nums[i];
                int complement = target - currentNum;

                if (numMap.ContainsKey(complement))
                {
                    return new int[] { numMap[complement], i };

                }
                if (!numMap.ContainsKey(currentNum))
                {
                    numMap.Add(currentNum, i);
                }
            }
            return null;
        }
    }
}
