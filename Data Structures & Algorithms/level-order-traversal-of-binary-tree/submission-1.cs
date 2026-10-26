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
    public List<List<int>> LevelOrder(TreeNode root) {
        List<List<int>> list = new List<List<int>>();
        GetNodeLevel(root, 1, list);
        return list;
    }

    private void GetNodeLevel(TreeNode root, int level, List<List<int>> list){
        if(root == null) return;
        if(list.Count < level) {
            list.Add(new List<int> {root.val});
        } else {
            list[level - 1].Add(root.val);
        }
        GetNodeLevel(root.left, level+1, list);
        GetNodeLevel(root.right, level+1, list);
    }
}
