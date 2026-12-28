public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
       Dictionary<int, int> freqDict =  new Dictionary<int, int>();

       for(int i=0; i< nums.Length; i++) {
            if(freqDict.ContainsKey(nums[i])) {
                freqDict[nums[i]] =  freqDict[nums[i]] + 1;
            } else {
                freqDict[nums[i]] = 1;
            }
       }
        return freqDict.OrderByDescending(x => x.Value).Take(k).Select(x => x.Key).ToArray();
    }
}
