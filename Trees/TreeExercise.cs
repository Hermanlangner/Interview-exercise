using System;
using System.Collections.Generic;
using System.Linq;

namespace Interview.Trees
{
    /// <summary>
    /// Tree exercises for interview candidates
    /// Complete the implementation of each method using tree algorithms
    /// </summary>
    public class TreeExercise
    {
        #region Basic Tree Operations

        /// <summary>
        /// Exercise 1: Count the total number of leaf nodes in a binary tree
        /// A leaf node is a node with no children (both left and right are null)
        /// Example: For tree    1
        ///                      / \
        ///                     2   3
        ///                    / \
        ///                   4   5
        /// Should return 3 (nodes 3, 4, and 5 are leaves)
        /// </summary>
        /// <param name="root">The root of the binary tree</param>
        /// <returns>Number of leaf nodes</returns>
        public static int CountLeaves(TreeNode root)
        {
            // TODO: Implement this method
            // Hint: A node is a leaf if both left and right children are null
            // Use recursion to count leaves in left and right subtrees
            // Base case: What should you return for a null node?
            if (root == null)
            {
                return 0;
            }

            if (root.Left == null && root.Right == null)
            {
                return 1;
            }


            return CountLeaves(root.Left) + CountLeaves(root.Right);
        }

        /// <summary>
        /// Exercise 2: Find the sum of all node values in a binary tree
        /// Example: For tree    1
        ///                      / \
        ///                     2   3
        ///                    / \
        ///                   4   5
        /// Should return 15 (1 + 2 + 3 + 4 + 5)
        /// </summary>
        /// <param name="root">The root of the binary tree</param>
        /// <returns>Sum of all node values</returns>
        public static int SumOfNodes(TreeNode root)
        {
            // TODO: Implement this method
            // Hint: Add current node value to sum of left and right subtrees
            // Don't forget the base case for null nodes
            // Pattern: current.Value + recursive(left) + recursive(right)
            if (root == null)
            {
                return 0;
            }

            return root.Value + SumOfNodes(root.Left) + SumOfNodes(root.Right);
        }

        /// <summary>
        /// Exercise 3: Find the minimum depth of a binary tree
        /// Minimum depth is the number of nodes along the shortest path from root to a leaf
        /// Example: For tree    1
        ///                      / \
        ///                     2   3
        ///                    /
        ///                   4
        /// Should return 2 (path 1->3)
        /// </summary>
        /// <param name="root">The root of the binary tree</param>
        /// <returns>Minimum depth of the tree</returns>
        public static int MinDepth(TreeNode root)
        {
            // TODO: Implement this method
            // Hint: Be careful with nodes that have only one child
            // The minimum depth should be to a leaf node
            // Special case: If a node has only one child, you must go through that child
            // Use Math.Min() to compare depths of left and right subtrees
            throw new NotImplementedException();
        }

        #endregion

        #region Tree Traversal

        /// <summary>
        /// Exercise 4: Implement iterative in-order traversal using a stack
        /// Should return the same result as recursive in-order traversal
        /// Example: For BST    4
        ///                     / \
        ///                    2   6
        ///                   / \ / \
        ///                  1  3 5  7
        /// Should return [1, 2, 3, 4, 5, 6, 7]
        /// </summary>
        /// <param name="root">The root of the binary tree</param>
        /// <returns>List of values in in-order sequence</returns>
        public static List<int> InOrderIterative(TreeNode root)
        {
            var result = new List<int>();
            var stack = new Stack<TreeNode>();

            // TODO: Implement iterative in-order traversal
            // Hint: Push all left nodes to stack, then process node and go right
            // Continue until stack is empty and current node is null
            // Pattern: Go left as far as possible, process node, then go right
            // Use a 'current' variable to track the current node
            TreeNode current = root;

            while (current != null || stack.Count > 0)
            {
                while (current != null)
                {
                    stack.Push(current);
                    current = current.Left;
                }
                current = stack.Pop();
                result.Add(current.Value);
                current = current.Right;
            }

            return result;
        }

        /// <summary>
        /// Exercise 5: Implement zigzag level order traversal
        /// Traverse the tree level by level, but alternate the direction
        /// First level left-to-right, second level right-to-left, etc.
        /// Example: For tree    1
        ///                      / \
        ///                     2   3
        ///                    / \ / \
        ///                   4  5 6  7
        /// Should return [[1], [3,2], [4,5,6,7]]
        /// </summary>
        /// <param name="root">The root of the binary tree</param>
        /// <returns>List of lists containing zigzag level order traversal</returns>
        public static List<List<int>> ZigzagLevelOrder(TreeNode root)
        {
            var result = new List<List<int>>();

            // TODO: Implement zigzag level order traversal
            // Hint: Use a queue for level order, but alternate how you add to result
            // Consider using a flag to track direction or check if level number is odd/even
            // You might want to use List.Reverse() for alternating levels
            // Don't forget to handle the null root case!
            throw new NotImplementedException();
        }

        #endregion

        #region Tree Properties and Validation

        /// <summary>
        /// Exercise 6: Check if a binary tree is height-balanced
        /// A height-balanced tree is one where the depths of the two subtrees
        /// of every node never differ by more than 1
        /// </summary>
        /// <param name="root">The root of the binary tree</param>
        /// <returns>True if the tree is height-balanced, false otherwise</returns>
        public static bool IsHeightBalanced(TreeNode root)
        {
            // TODO: Implement this method
            // Hint: Calculate height of left and right subtrees
            // Check if difference is at most 1 AND both subtrees are balanced
            // Consider returning -1 to indicate unbalanced in helper method
            // You'll need a helper method that returns height or -1 for unbalanced
            return HeightUnbalancedHelper(root) != -1;
        }

        private static int HeightUnbalancedHelper(TreeNode node)
        {
            if (node == null)
            {
                return 0;
            }

            int left = HeightUnbalancedHelper(node.Left);
            if (left == -1)
            {
                return -1;
            }

            int right = HeightUnbalancedHelper(node.Right);
            if (right == -1)
            {
                return -1;
            }

            if (Math.Abs(left - right) > 1)
            {
                return -1;
            }

            return Math.Max(left, right) + 1;
        }

        /// <summary>
        /// Exercise 7: Check if a binary tree is a complete binary tree
        /// A complete binary tree is one where all levels are fully filled
        /// except possibly the last level, which is filled from left to right
        /// Example: Complete:     1        Not Complete:    1
        ///                        / \                       / \
        ///                       2   3                     2   3
        ///                      / \                         \   \
        ///                     4   5                         4   5
        /// </summary>
        /// <param name="root">The root of the binary tree</param>
        /// <returns>True if the tree is complete, false otherwise</returns>
        public static bool IsCompleteBinaryTree(TreeNode root)
        {
            // TODO: Implement this method
            // Hint: Use level-order traversal with a queue
            // Once you encounter a null node, all subsequent nodes must also be null
            // Use a flag to track if you've seen a null node
            // Queue should allow null nodes to be enqueued
            throw new NotImplementedException();
        }

        /// <summary>
        /// Exercise 8: Find the maximum value in each level of a binary tree
        /// Example: For tree    1
        ///                      / \
        ///                     3   2
        ///                    / \   \
        ///                   5   3   9
        /// Should return [1, 3, 9]
        /// </summary>
        /// <param name="root">The root of the binary tree</param>
        /// <returns>List containing the maximum value at each level</returns>
        public static List<int> LevelMaximums(TreeNode root)
        {
            // TODO: Implement this method
            // Hint: Use level-order traversal and track the maximum for each level
            // Process all nodes at a level before moving to the next
            // Use Math.Max() to find the maximum value
            // Remember to handle null root
            var result = new List<int>();
            if (root == null)
            {
                return result;
            }

            var q = new Queue<TreeNode>();
            q.Enqueue(root);

            while (q.Count > 0)
            {
                int levelCount = q.Count;
                int maxVal = int.MinValue;

                for (int i = 0; i < levelCount; i++)
                {
                    var node = q.Dequeue();
                    maxVal = Math.Max(maxVal, node.Value);

                    if (node.Left != null) q.Enqueue(node.Left);
                    if (node.Right != null) q.Enqueue(node.Right);
                }

                result.Add(maxVal);
            }

            return result;
        }

        #endregion

        #region Path and Search Operations

        /// <summary>
        /// Exercise 9: Find all root-to-leaf paths that sum to a target value
        /// Example: For tree    5          and target sum = 12
        ///                      / \
        ///                     4   8
        ///                    /   / \
        ///                   2   4   1
        /// Should return [[5,4,2], [5,8,4]] (paths that sum to 12)
        /// Note: Return empty list if no paths found
        /// </summary>
        /// <param name="root">The root of the binary tree</param>
        /// <param name="targetSum">The target sum to find</param>
        /// <returns>List of paths (each path is a list of values)</returns>
        public static List<List<int>> PathsWithSum(TreeNode root, int targetSum)
        {
            var result = new List<List<int>>();
            var currentPath = new List<int>();

            // TODO: Implement the helper method below
            PathsWithSumHelper(root, targetSum, currentPath, result);
            return result;
        }

        private static void PathsWithSumHelper(TreeNode node, int remainingSum,
            List<int> currentPath, List<List<int>> result)
        {
            // TODO: Implement this helper method
            // Hint: Add current node to path, check if leaf and sum matches
            // Recursively check left and right subtrees
            // Don't forget to remove the node from path when backtracking (currentPath.RemoveAt)
            // When adding to result, create a new list: new List<int>(currentPath)
            // Remember: a leaf has both left and right as null
            if (node == null)
            {
                return;
            }

            currentPath.Add(node.Value);

            bool isLeaf = node.Left == null && node.Right == null;
            if (isLeaf && remainingSum == node.Value)
            {
                result.Add(new List<int>(currentPath));
            }
            else
            {
                int next = remainingSum - node.Value;
                PathsWithSumHelper(node.Left, next, currentPath, result);
                PathsWithSumHelper(node.Right, next, currentPath, result);
            }

            currentPath.RemoveAt(currentPath.Count - 1);
        }

        /// <summary>
        /// Exercise 10: Find the distance between two nodes in a binary tree
        /// Distance is the number of edges in the shortest path between the nodes
        /// Example: For tree    1
        ///                      / \
        ///                     2   3
        ///                    / \
        ///                   4   5
        /// Distance between 4 and 5 is 2, distance between 4 and 3 is 3
        /// </summary>
        /// <param name="root">The root of the binary tree</param>
        /// <param name="val1">Value of first node</param>
        /// <param name="val2">Value of second node</param>
        /// <returns>Distance between the two nodes, or -1 if one doesn't exist</returns>
        public static int FindDistance(TreeNode root, int val1, int val2)
        {
            // TODO: Implement this method
            // Hint: Find the Lowest Common Ancestor (LCA) first
            // Then find distances from LCA to each node and sum them
            // You'll need helper methods for finding LCA and finding distance from a node
            // Return -1 if either node doesn't exist
            var lca = FindLca(root, val1, val2);
            if (lca == null)
            {
                return -1;
            }

            int d1 = DistanceFrom(lca, val1);
            int d2 = DistanceFrom(lca, val2);

            if (d1 == -1 || d2 == -1)
            {
                return -1;
            }

            return d1 + d2;
        }

        private static TreeNode FindLca(TreeNode node, int v1, int v2)
        {
            if (node == null)
            {
                return null;
            }
            if (node.Value == v1 || node.Value == v2)
            {
                return node;
            }

            var left = FindLca(node.Left, v1, v2);
            var right = FindLca(node.Right, v1, v2);

            if (left != null && right != null)
            {
                return node;
            }
            return left ?? right;
        }

        private static int DistanceFrom(TreeNode node, int target)
        {
            if (node == null)
            {
                return -1;
            }
            if (node.Value == target)
            {
                return 0;
            }

            int left = DistanceFrom(node.Left, target);
            if (left != -1)
            {
                return left + 1;
            }

            int right = DistanceFrom(node.Right, target);
            if (right != -1)
            {
                return right + 1;
            }

            return -1;
        }

        #endregion

        #region Tree Manipulation

        /// <summary>
        /// Exercise 11: Flatten a binary tree to a linked list in-place
        /// The "linked list" should use the right child pointers, with left pointers null
        /// The order should be the same as pre-order traversal
        /// Example: For tree    1        Result:  1
        ///                      / \                 \
        ///                     2   5                 2
        ///                    / \   \                 \
        ///                   3   4   6                 3
        ///                                              \
        ///                                               4
        ///                                                \
        ///                                                 5
        ///                                                  \
        ///                                                   6
        /// </summary>
        /// <param name="root">The root of the binary tree to flatten</param>
        public static void FlattenTree(TreeNode root)
        {
            // TODO: Implement this method
            // Hint: You can use recursion or iteration with a stack
            // For recursion: flatten left and right subtrees, then rearrange
            // Make sure to handle the connections properly
            // Consider using a helper that returns the tail of the flattened list
            // Remember to set left child to null after rearranging
            TreeNode FlattenAndReturnTail(TreeNode node)
            {
                if (node == null)
                {
                    return null;
                }

                TreeNode leftTail = FlattenAndReturnTail(node.Left);
                TreeNode rightTail = FlattenAndReturnTail(node.Right);

                if (leftTail != null)
                {
                    leftTail.Right = node.Right;
                    node.Right = node.Left;
                    node.Left = null;
                }
                else
                {
                    node.Left = null;
                }

                return rightTail ?? leftTail ?? node;
            }

            _ = FlattenAndReturnTail(root);
        }

        /// <summary>
        /// Exercise 12: Prune a binary tree by removing subtrees that don't contain a 1
        /// Remove all subtrees (including the root) that don't contain at least one 1
        /// Example: For tree    0        Result:    0
        ///                      / \                  \
        ///                     0   1                  1
        ///                        / \                  \
        ///                       0   1                  1
        /// </summary>
        /// <param name="root">The root of the binary tree</param>
        /// <returns>Root of the pruned tree (might be null)</returns>
        public static TreeNode PruneTree(TreeNode root)
        {
            // TODO: Implement this method
            // Hint: Use post-order traversal (process children before parent)
            // A subtree contains a 1 if the node is 1 OR any child contains a 1
            // Return null to remove a subtree
            // Process children first, then decide whether to keep current node
            throw new NotImplementedException();
        }

        #endregion

        #region Advanced Exercises

        /// <summary>
        /// Exercise 13 (Advanced): Find the vertical order traversal of a binary tree
        /// Group nodes by their horizontal distance from root (root is at distance 0,
        /// left child is at distance -1, right child is at distance +1)
        /// Within each vertical line, order nodes by their level (top to bottom)
        /// Example: For tree    1
        ///                      / \
        ///                     2   3
        ///                    / \ / \
        ///                   4  5 6  7
        /// Should return [[4], [2], [1,5,6], [3], [7]]
        /// </summary>
        /// <param name="root">The root of the binary tree</param>
        /// <returns>List of lists containing vertical order traversal</returns>
        public static List<List<int>> VerticalOrderTraversal(TreeNode root)
        {
            var result = new List<List<int>>();

            // TODO: Implement this method
            // Hint: Use a dictionary to group nodes by horizontal distance
            // Consider using BFS with a queue that stores (node, distance) pairs
            // Sort the dictionary keys to get the correct order
            // Use a Queue<(TreeNode node, int column)> for level-order traversal
            // Track min and max columns to know the range
            throw new NotImplementedException();
        }

        /// <summary>
        /// Exercise 14 (Advanced): Construct a Binary Search Tree from preorder traversal
        /// Given a preorder traversal of a BST, reconstruct the tree
        /// Example: preorder = [8,5,1,7,10,12]
        /// Results in BST:      8
        ///                     / \
        ///                    5   10
        ///                   / \    \
        ///                  1   7   12
        /// </summary>
        /// <param name="preorder">Array containing preorder traversal of a BST</param>
        /// <returns>Root of the constructed BST</returns>
        public static TreeNode ConstructBSTFromPreorder(int[] preorder)
        {
            // TODO: Implement this method
            // Hint: First element is always the root
            // Use the BST property: left subtree has smaller values, right has larger
            // Consider using bounds to validate node placement
            // Use a helper method with min/max bounds and an index reference
            // Pass index by reference (use 'ref' keyword) to track position in array
            throw new NotImplementedException();
        }

        /// <summary>
        /// Exercise 15 (Challenging): Find the maximum path sum in a binary tree
        /// A path can start and end at any nodes (but must go downward)
        /// The path must contain at least one node
        /// Example: For tree    -10
        ///                       / \
        ///                      9   20
        ///                         / \
        ///                        15  7
        /// Maximum path sum is 42 (15->20->7)
        /// </summary>
        /// <param name="root">The root of the binary tree</param>
        /// <returns>Maximum path sum</returns>
        public static int MaxPathSum(TreeNode root)
        {
            int maxSum = int.MinValue;
            // TODO: Implement the helper method below
            MaxPathSumHelper(root, ref maxSum);
            return maxSum;
        }

        private static int MaxPathSumHelper(TreeNode node, ref int maxSum)
        {
            // TODO: Implement this helper method
            // Hint: For each node, calculate the maximum path that goes through it
            // This includes: node only, node + left path, node + right path, node + both paths
            // Return the maximum sum that can be extended to the parent
            // Use Math.Max(0, recursiveCall) to ignore negative paths
            // Update maxSum with the best path through current node
            throw new NotImplementedException();
        }

        #endregion
    }
}
