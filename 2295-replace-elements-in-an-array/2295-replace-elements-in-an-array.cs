public class Solution {
    public int[] ArrayChange(int[] nums, int[][] operations) {
		Dictionary<int,int> d = new Dictionary<int,int>();
		for(int i =0; i< nums.Length;i++){
			d[nums[i]] = i;
		}
		for(int j =0; j < operations.Length; j++){
            int index = d[operations[j][0]];
			d.Remove(operations[j][0]);
			nums[index] = operations[j][1];
			d[operations[j][1]] = index;
			
 		}return nums;
		
    }
}