public class Solution {
    public string ResultingString(string s) {
        int l = s.Length;
        Stack<char> st = new Stack<char>();
        for (int i = 0; i < l; i++){
            if (st.Count == 0)  st.Push(s[i]);
            else
            {
                char a = st.Peek();
                if (a + 1 == s[i] || a - 1 == s[i] || (a == 'a' && s[i] == 'z') || (a == 'z' && s[i] == 'a'))
                    st.Pop(); 
                else
                    st.Push(s[i]); 
            }
        }
        StringBuilder sb = new StringBuilder();
        while (st.Count > 0)    sb.Append(st.Pop());
        char[] chars = sb.ToString().ToCharArray();
        Array.Reverse(chars);
        return new string(chars);

        
    }
}