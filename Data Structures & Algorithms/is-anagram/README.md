# NeetCode — Problem 2: Valid Anagram

**Difficulty:** Easy  
**Language:** C#  
**Problem:** Given two strings `s` and `t`, return `true` if the two strings are anagrams of each other, otherwise return `false`. Two strings are **anagrams** if they contain the same characters, with each character appearing the same number of times, regardless of order.

---

## Approach & Explanation

### 1. Length Check (Early Exit)
To save time right away, first compare whether `s` and `t` have the same number of letters (`s.Length != t.Length`). If their lengths do not match, they **cannot** be anagrams, so we return `false` immediately.

### 2. Verification (Character Frequency Counter)
Create an integer array of size `26` (one slot for each lowercase English letter `'a'`–`'z'`), initialized to `0` by default in C#:
1. For each character in the first string `s`, increment its counter (`charCount[s[i] - 'a']++`).
2. For each character in the second string `t`, decrement its counter (`charCount[t[i] - 'a']--`), bringing matching character counts back down toward `0`.

### 3. Check
Loop through `charCount`:
- If **any** value is not `0`, the character frequencies didn't match — return `false` (not an anagram).
- If **all** values are `0`, return `true` (valid anagram).

---

## C# Solution

```csharp
public class Solution {
    public bool IsAnagram(string s, string t) {
        // 1. Early exit if lengths differ
        if (s.Length != t.Length) {
            return false;
        }

        // 2. Frequency array for 'a'-'z', initialized to 0
        int[] charCount = new int[26];

        for (int i = 0; i < s.Length; i++) {
            charCount[s[i] - 'a']++; // Increment for character in s
            charCount[t[i] - 'a']--; // Decrement for character in t
        }

        // 3. Check that all counts balanced back to 0
        foreach (int count in charCount) {
            if (count != 0) {
                return false;
            }
        }

        return true;
    }
}
```

### Complexity
- **Time Complexity:** `O(n)` — single pass over both strings + fixed 26-element check.
- **Space Complexity:** `O(1)` — fixed-size array of 26 integers.

---

## Notes Diagram

![Valid Anagram Explanation](./explanation.png)
