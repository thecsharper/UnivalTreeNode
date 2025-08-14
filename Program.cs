var solution = new Solution();
// Construct example tree:
//       0
//      / \
//     1   0
//        / \
//       1   0
//      / \
//     1   1
TreeNode root = new TreeNode(0);
root._left = new TreeNode(1);
root._right = new TreeNode(0);
root._right._left = new TreeNode(1);
root._right._right = new TreeNode(0);
root._right._left._left = new TreeNode(1);
root._right._left._right = new TreeNode(1);

int result = solution.CountUnivalSubtrees(root);
Console.WriteLine($"Number of unival subtrees: {result}"); // Output: 7

// Definition for a binary tree node
public class TreeNode
{
    public int _val;
    public TreeNode _left;
    public TreeNode _right;

    public TreeNode(int val = 0, TreeNode? left = null, TreeNode? right = null)
    {
        _val = val;
        _left = left!;
        _right = right!;
    }
}

public class Solution
{
    public int CountUnivalSubtrees(TreeNode root)
    {
        if (root == null)
            return 0;

        var (isUnival, count, _) = CountUnivalHelper(root);
        return count;
    }

    private (bool isUnival, int count, int value) CountUnivalHelper(TreeNode node)
    {
        // Base case: null node
        if (node == null)
            return (true, 0, 0); // Null is considered unival with no count

        // Recurse on left and right subtrees
        var leftResult = CountUnivalHelper(node._left);
        var rightResult = CountUnivalHelper(node._right);

        // Total count includes left and right counts, plus current node
        int totalCount = leftResult.count + rightResult.count + 1; // Current node is always unival

        // Check if current subtree is unival
        bool isUnival = true;
        if (!leftResult.isUnival || !rightResult.isUnival)
        {
            isUnival = false;
        }
        else
        {
            // If left subtree exists and is unival, check if its value matches
            if (node._left != null && leftResult.value != node._val)
                isUnival = false;
            // If right subtree exists and is unival, check if its value matches
            if (node._right != null && rightResult.value != node._val)
                isUnival = false;
        }

        // Return result: (isUnival, total count, current node's value)
        return (isUnival, totalCount, node._val);
    }
}