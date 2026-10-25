/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {
    private TreeNode lca = null;
    public TreeNode LowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q) {
        lca = null;
        Count(root, p, q);
        return lca;
    }

    private int Count(TreeNode root, TreeNode p, TreeNode q) {
        if(root == null) return 0;
        int left = Count(root.left, p, q);
        int right = Count(root.right, p, q);
        int self = (root.val == p.val || root.val == q.val) ? 1 : 0;
        int total = self + left + right;
        if(total == 2 && lca == null) lca = root;
        return total;
    }
}
