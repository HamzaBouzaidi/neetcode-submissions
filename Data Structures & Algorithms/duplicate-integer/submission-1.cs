public class Solution {
    public bool hasDuplicate(int[] nums) {


//hashset has unique number it can online exist once 

       HashSet<int> SeeNumbers = new HashSet<int>();

      foreach(int num in nums){

        if (SeeNumbers.Contains(num)){
            return true;

        }
        SeeNumbers.Add(num);
      }

return false;
       }

    }
