public class Solution {
     public int MajorityElement(int[] nums)
 {
     Dictionary<int, int> counter = new Dictionary<int, int>();
     int maxCount = 0;
     int res = 0;
     for (int i = 0; i < nums.Length; i++) 
     {
         if (counter.ContainsKey(nums[i]))
         {
             counter[nums[i]]++;
         }
         else
         {
             counter.Add(nums[i], 1);
         }
     }
     foreach (var item in counter) 
     {
         if (item.Value > maxCount) 
         {
             maxCount = item.Value;
             res= item.Key;
         }
         
     }

     return res;
 }
}