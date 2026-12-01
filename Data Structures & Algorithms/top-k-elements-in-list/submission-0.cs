public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
   Dictionary<int, int> counter = new Dictionary<int, int>();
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
   var sorted = counter.ToList();
   int[] res = new int[k];
   for (int i = 0; i < sorted.Count; i++)
   {
       for (int j = i + 1; j < sorted.Count; j++)
       {
           if (sorted[j].Value > sorted[i].Value)
           {
              var temp = sorted[i];
               sorted[i] = sorted[j];
               sorted[j] = temp;
           }
       }
   }
   for (int i = 0; i < k; i++)
   {
       res[i]=sorted[i].Key;
   }
   return res;
    }
}
