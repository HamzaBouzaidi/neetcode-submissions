using System.Linq; 
public class Solution {
    public bool IsAnagram(string s, string t) {

 if (s.Length !=t.Length){
            return false;

        }

        int[] CharCount = new int[26];

        for (int i = 0; i < s.Length; i++) {
CharCount[s[i] - 'a']++;
CharCount[t[i] - 'a']--;
        }
        foreach(int count in CharCount){
            if( count != 0){
                return false;

            }
        }
        return true;
    }
}
