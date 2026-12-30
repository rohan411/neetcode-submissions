public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int n = nums.Length;
        int[] prefixProduct = new int[n];
        int[] suffixProduct = new int[n];
        int[] finalProduct = new int[n];
        prefixProduct[0] = 1;
        suffixProduct[n-1] = 1;
        for(int i = 1; i< n; i++) {
            prefixProduct[i] = prefixProduct[i-1]*nums[i-1];
        }
        for(int j = n-2; j >= 0 ; j--) {
            suffixProduct[j] = suffixProduct[j+1]*nums[j+1];
        }
        for(int i = 0; i< n; i++) {
            finalProduct[i] = prefixProduct[i]*suffixProduct[i];
        }
        return finalProduct;
    }
}
