public class Solution {
    public string ReplaceDigits(string s) {
        StringBuilder ans = new StringBuilder();
        
        for (int i = 0; i < s.Length; i += 2) {
            ans.Append(s[i]);
            
            if (i + 1 < s.Length) {
                char shifted = (char)(s[i] + (s[i + 1] - '0'));
                ans.Append(shifted);
            }
        }
        
        return ans.ToString();
    }
}