public class Solution {

      public string Encode(IList<string> strs)
  {
      StringBuilder result = new StringBuilder();
      foreach (var str in strs) 
      {
          result.Append(str.Length);
          result.Append("_");
          result.Append(str);
      }
      return result.ToString();
  }

  public List<string> Decode(string s)
  {
      List<string> result = new List<string>();
      int i = 0;
      while (i < s.Length)
      {
          string number = "";
          while (s[i] != '_')
          {
              number += s[i];
              i++;
          }
          int length = int.Parse(number);
          i++;
          string word = s.Substring(i, length);
          result.Add(word);
          i += length;
      }
      return result;
  }
}
