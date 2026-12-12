public class Solution {
    public long MaxProduct(int[] nums) {
        List<long> l = new List<long>();
        for(int i = 0; i < nums.Length; i++){
            if(nums[i] != 0) l.Add(Math.Abs(nums[i]));
        }
        if(l.Count < 2) return 0;
        l.Sort();
        l.Reverse();
        return (l[0] * l[1] * 100000);

    }
}