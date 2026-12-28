public class Solution {
    public int NumPairsDivisibleBy60(int[] time) {
        int[] seen = new int[60];
        int count = 0;
        for(int i= 0; i < time.Length ; i++) {
          int r = time[i]%60;
          int needed;
          if(r == 0) needed = 0;
          else needed = 60-r;
          
          count += seen[needed];
          seen[r]++;
        }
        return count;
    }
}
