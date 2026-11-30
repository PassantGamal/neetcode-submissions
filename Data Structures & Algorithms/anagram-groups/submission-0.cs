public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
         Dictionary<string,List<string>>groups=new  Dictionary<string,List<string>>();
         for(int i=0;i<strs.Length;i++){
            char[]chars=strs[i].ToCharArray();
            Array.Sort(chars);
             string key = new string(chars);
             if(groups.ContainsKey(key)){
                groups[key].Add(strs[i]);
             }
             else{
                groups[key]=new List<string>{strs[i]};
             }
         }
         return groups.Values.ToList();
    }
}
