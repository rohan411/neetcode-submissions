public class Solution {
    public int SubarraySum(int[] nums, int k) {
        int count = 0;
        var dict = new Dictionary<int, int>();
        int sum = 0;
        dict[0] = 1;
        for(int i =0; i < nums.Length; i++) {
            sum += nums[i];
            if(dict.ContainsKey(sum-k)) {
                count += dict[sum-k];
            }
            dict[sum] = dict.GetValueOrDefault(sum) + 1;
        }
        return count;
    }
}