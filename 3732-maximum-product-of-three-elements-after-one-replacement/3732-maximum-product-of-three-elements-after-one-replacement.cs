public class Solution {
    public long MaxProduct(int[] nums) {
        PriorityQueue<long,long> pq = new PriorityQueue<long,long>();
        for(int i = 0; i < nums.Length; i++){
            if(nums[i] != 0) pq.Enqueue(Math.Abs(nums[i]), -1*Math.Abs(nums[i]));
        }
        if(pq.Count < 2) return 0;
        long a = pq.Dequeue();
        long b = pq.Dequeue();
        Console.WriteLine(a); Console.WriteLine(b);
        return (a*b* 100000);

    }
}