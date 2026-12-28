public class Solution {
    public void Rotate(int[][] matrix) {
        // reverse rows order
        int n = matrix.Length;
        for(int i = 0; i < n/2; i++)
        {
            (matrix[i], matrix[n-1-i]) = (matrix[n-1-i], matrix[i]);
        }

        // transpose
        for(int i = 0; i< n; i++) {
            for(int j= i+1; j< n; j++) {
                (matrix[i][j], matrix[j][i]) = (matrix[j][i], matrix[i][j]);
            }
        }
        // string result = string.Empty;
        // for(int i=0; i < n; i++) {
        //     for(int j=0; j< n; j++) {
        //         Console.Write(matrix[i][j]);
        //     }
        // }
    }
}
