using System;
using System.Collections.Generic;
using System.Linq;

namespace Interview.Trees
{
    /// <summary>
    /// Example implementations of common tree algorithms and operations
    /// These demonstrate fundamental tree traversal, manipulation, and analysis techniques
    /// </summary>
    public class TreeExample
    {
        #region Tree Traversal Methods

        /// <summary>
        /// Performs in-order traversal of a binary tree (Left -> Root -> Right)
        /// For BST, this gives nodes in ascending order
        /// </summary>
        public static List<int> InOrderTraversal(TreeNode root)
        {
            var result = new List<int>();
            InOrderHelper(root, result);
            return result;
        }

        private static void InOrderHelper(TreeNode node, List<int> result)
        {
            if (node == null) return;

            InOrderHelper(node.Left, result);
            result.Add(node.Value);
            InOrderHelper(node.Right, result);
        }

        /// <summary>
        /// Performs pre-order traversal of a binary tree (Root -> Left -> Right)
        /// Useful for copying trees or expressing trees as strings
        /// </summary>
        public static List<int> PreOrderTraversal(TreeNode root)
        {
            var result = new List<int>();
            PreOrderHelper(root, result);
            return result;
        }

        private static void PreOrderHelper(TreeNode node, List<int> result)
        {
            if (node == null) return;

            result.Add(node.Value);
            PreOrderHelper(node.Left, result);
            PreOrderHelper(node.Right, result);
        }

        /// <summary>
        /// Performs post-order traversal of a binary tree (Left -> Right -> Root)
        /// Useful for deleting trees or calculating sizes
        /// </summary>
        public static List<int> PostOrderTraversal(TreeNode root)
        {
            var result = new List<int>();
            PostOrderHelper(root, result);
            return result;
        }

        private static void PostOrderHelper(TreeNode node, List<int> result)
        {
            if (node == null) return;

            PostOrderHelper(node.Left, result);
            PostOrderHelper(node.Right, result);
            result.Add(node.Value);
        }

        /// <summary>
        /// Performs level-order traversal (BFS) of a binary tree
        /// Returns a list of lists where each inner list contains nodes at that level
        /// </summary>
        public static List<List<int>> LevelOrderTraversal(TreeNode root)
        {
            var result = new List<List<int>>();
            if (root == null) return result;

            var queue = new Queue<TreeNode>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                int levelSize = queue.Count;
                var currentLevel = new List<int>();

                for (int i = 0; i < levelSize; i++)
                {
                    var node = queue.Dequeue();
                    currentLevel.Add(node.Value);

                    if (node.Left != null)
                        queue.Enqueue(node.Left);
                    if (node.Right != null)
                        queue.Enqueue(node.Right);
                }

                result.Add(currentLevel);
            }

            return result;
        }

        #endregion

        #region Tree Properties

        /// <summary>
        /// Calculates the height of a binary tree
        /// Height is the number of edges on the longest path from root to leaf
        /// </summary>
        public static int GetHeight(TreeNode root)
        {
            if (root == null) return -1; // Height of empty tree is -1

            int leftHeight = GetHeight(root.Left);
            int rightHeight = GetHeight(root.Right);

            return Math.Max(leftHeight, rightHeight) + 1;
        }

        /// <summary>
        /// Counts the total number of nodes in a binary tree
        /// </summary>
        public static int GetSize(TreeNode root)
        {
            if (root == null) return 0;

            return 1 + GetSize(root.Left) + GetSize(root.Right);
        }

        /// <summary>
        /// Checks if a binary tree is balanced
        /// A balanced tree has left and right subtree heights that differ by at most 1
        /// </summary>
        public static bool IsBalanced(TreeNode root)
        {
            return CheckBalance(root) != -1;
        }

        private static int CheckBalance(TreeNode node)
        {
            if (node == null) return 0;

            int leftHeight = CheckBalance(node.Left);
            if (leftHeight == -1) return -1;

            int rightHeight = CheckBalance(node.Right);
            if (rightHeight == -1) return -1;

            if (Math.Abs(leftHeight - rightHeight) > 1)
                return -1;

            return Math.Max(leftHeight, rightHeight) + 1;
        }

        /// <summary>
        /// Checks if a binary tree is a valid Binary Search Tree
        /// </summary>
        public static bool IsValidBST(TreeNode root)
        {
            return IsValidBSTHelper(root, long.MinValue, long.MaxValue);
        }

        private static bool IsValidBSTHelper(TreeNode node, long min, long max)
        {
            if (node == null) return true;

            if (node.Value <= min || node.Value >= max)
                return false;

            return IsValidBSTHelper(node.Left, min, node.Value) &&
                   IsValidBSTHelper(node.Right, node.Value, max);
        }

        /// <summary>
        /// Checks if two binary trees are identical
        /// </summary>
        public static bool AreSameTrees(TreeNode tree1, TreeNode tree2)
        {
            if (tree1 == null && tree2 == null) return true;
            if (tree1 == null || tree2 == null) return false;

            return tree1.Value == tree2.Value &&
                   AreSameTrees(tree1.Left, tree2.Left) &&
                   AreSameTrees(tree1.Right, tree2.Right);
        }

        /// <summary>
        /// Checks if a tree is symmetric (mirror image of itself)
        /// </summary>
        public static bool IsSymmetric(TreeNode root)
        {
            if (root == null) return true;
            return IsMirror(root.Left, root.Right);
        }

        private static bool IsMirror(TreeNode left, TreeNode right)
        {
            if (left == null && right == null) return true;
            if (left == null || right == null) return false;

            return left.Value == right.Value &&
                   IsMirror(left.Left, right.Right) &&
                   IsMirror(left.Right, right.Left);
        }

        #endregion

        #region Tree Search and Path Operations

        /// <summary>
        /// Searches for a value in a binary tree using DFS
        /// </summary>
        public static bool SearchValue(TreeNode root, int target)
        {
            if (root == null) return false;

            if (root.Value == target) return true;

            return SearchValue(root.Left, target) || SearchValue(root.Right, target);
        }

        /// <summary>
        /// Searches for a value in a Binary Search Tree (more efficient)
        /// </summary>
        public static bool SearchBST(TreeNode root, int target)
        {
            if (root == null) return false;

            if (root.Value == target) return true;

            if (target < root.Value)
                return SearchBST(root.Left, target);
            else
                return SearchBST(root.Right, target);
        }

        /// <summary>
        /// Finds the minimum value in a binary tree
        /// </summary>
        public static int FindMinimum(TreeNode root)
        {
            if (root == null) throw new ArgumentNullException(nameof(root));

            int minValue = root.Value;

            if (root.Left != null)
            {
                int leftMin = FindMinimum(root.Left);
                minValue = Math.Min(minValue, leftMin);
            }

            if (root.Right != null)
            {
                int rightMin = FindMinimum(root.Right);
                minValue = Math.Min(minValue, rightMin);
            }

            return minValue;
        }

        /// <summary>
        /// Finds the minimum value in a Binary Search Tree (more efficient)
        /// </summary>
        public static int FindMinimumBST(TreeNode root)
        {
            if (root == null) throw new ArgumentNullException(nameof(root));

            while (root.Left != null)
                root = root.Left;

            return root.Value;
        }

        /// <summary>
        /// Finds the maximum depth of a binary tree
        /// </summary>
        public static int MaxDepth(TreeNode root)
        {
            if (root == null) return 0;

            int leftDepth = MaxDepth(root.Left);
            int rightDepth = MaxDepth(root.Right);

            return Math.Max(leftDepth, rightDepth) + 1;
        }

        /// <summary>
        /// Checks if there exists a path from root to leaf with given sum
        /// </summary>
        public static bool HasPathSum(TreeNode root, int targetSum)
        {
            if (root == null) return false;

            // Check if we're at a leaf node
            if (root.Left == null && root.Right == null)
                return root.Value == targetSum;

            // Recursively check left and right subtrees
            return HasPathSum(root.Left, targetSum - root.Value) ||
                   HasPathSum(root.Right, targetSum - root.Value);
        }

        /// <summary>
        /// Finds all root-to-leaf paths in a binary tree
        /// </summary>
        public static List<string> GetAllPaths(TreeNode root)
        {
            var result = new List<string>();
            if (root != null)
                GetAllPathsHelper(root, "", result);
            return result;
        }

        private static void GetAllPathsHelper(TreeNode node, string path, List<string> result)
        {
            if (node.Left == null && node.Right == null)
            {
                result.Add(path + node.Value);
                return;
            }

            string currentPath = path + node.Value + "->";

            if (node.Left != null)
                GetAllPathsHelper(node.Left, currentPath, result);
            if (node.Right != null)
                GetAllPathsHelper(node.Right, currentPath, result);
        }

        #endregion

        #region Tree Manipulation

        /// <summary>
        /// Inverts a binary tree (mirrors it)
        /// </summary>
        public static TreeNode InvertTree(TreeNode root)
        {
            if (root == null) return null;

            // Swap left and right children
            TreeNode temp = root.Left;
            root.Left = root.Right;
            root.Right = temp;

            // Recursively invert subtrees
            InvertTree(root.Left);
            InvertTree(root.Right);

            return root;
        }

        /// <summary>
        /// Inserts a value into a Binary Search Tree
        /// </summary>
        public static TreeNode InsertIntoBST(TreeNode root, int value)
        {
            if (root == null)
                return new TreeNode(value);

            if (value < root.Value)
                root.Left = InsertIntoBST(root.Left, value);
            else if (value > root.Value)
                root.Right = InsertIntoBST(root.Right, value);

            return root;
        }

        /// <summary>
        /// Deletes a node from a Binary Search Tree
        /// </summary>
        public static TreeNode DeleteFromBST(TreeNode root, int value)
        {
            if (root == null) return null;

            if (value < root.Value)
            {
                root.Left = DeleteFromBST(root.Left, value);
            }
            else if (value > root.Value)
            {
                root.Right = DeleteFromBST(root.Right, value);
            }
            else
            {
                // Node to delete found

                // Case 1: No children
                if (root.Left == null && root.Right == null)
                    return null;

                // Case 2: One child
                if (root.Left == null)
                    return root.Right;
                if (root.Right == null)
                    return root.Left;

                // Case 3: Two children
                // Find the inorder successor (minimum in right subtree)
                TreeNode successor = FindMin(root.Right);
                root.Value = successor.Value;
                root.Right = DeleteFromBST(root.Right, successor.Value);
            }

            return root;
        }

        private static TreeNode FindMin(TreeNode node)
        {
            while (node.Left != null)
                node = node.Left;
            return node;
        }

        /// <summary>
        /// Constructs a binary tree from inorder and preorder traversals
        /// </summary>
        public static TreeNode BuildTree(int[] preorder, int[] inorder)
        {
            if (preorder == null || inorder == null || preorder.Length == 0)
                return null;

            return BuildTreeHelper(preorder, inorder, 0, 0, inorder.Length - 1);
        }

        private static int preorderIndex = 0;
        private static TreeNode BuildTreeHelper(int[] preorder, int[] inorder,
            int preStart, int inStart, int inEnd)
        {
            if (preStart > preorder.Length - 1 || inStart > inEnd)
                return null;

            TreeNode root = new TreeNode(preorder[preStart]);

            int inorderIndex = Array.IndexOf(inorder, root.Value, inStart, inEnd - inStart + 1);

            root.Left = BuildTreeHelper(preorder, inorder, preStart + 1, inStart, inorderIndex - 1);
            root.Right = BuildTreeHelper(preorder, inorder,
                preStart + inorderIndex - inStart + 1, inorderIndex + 1, inEnd);

            return root;
        }

        #endregion

        #region Advanced Tree Operations

        /// <summary>
        /// Finds the Lowest Common Ancestor of two nodes in a binary tree
        /// </summary>
        public static TreeNode FindLCA(TreeNode root, int p, int q)
        {
            if (root == null) return null;

            if (root.Value == p || root.Value == q)
                return root;

            TreeNode leftLCA = FindLCA(root.Left, p, q);
            TreeNode rightLCA = FindLCA(root.Right, p, q);

            if (leftLCA != null && rightLCA != null)
                return root;

            return leftLCA ?? rightLCA;
        }

        /// <summary>
        /// Finds the Lowest Common Ancestor in a Binary Search Tree (more efficient)
        /// </summary>
        public static TreeNode FindLCAInBST(TreeNode root, int p, int q)
        {
            if (root == null) return null;

            // Both nodes are on left
            if (p < root.Value && q < root.Value)
                return FindLCAInBST(root.Left, p, q);

            // Both nodes are on right
            if (p > root.Value && q > root.Value)
                return FindLCAInBST(root.Right, p, q);

            // Nodes are on different sides or one is the root
            return root;
        }

        /// <summary>
        /// Serializes a binary tree to a string
        /// </summary>
        public static string Serialize(TreeNode root)
        {
            if (root == null) return "null";

            var result = new List<string>();
            SerializeHelper(root, result);
            return string.Join(",", result);
        }

        private static void SerializeHelper(TreeNode node, List<string> result)
        {
            if (node == null)
            {
                result.Add("null");
                return;
            }

            result.Add(node.Value.ToString());
            SerializeHelper(node.Left, result);
            SerializeHelper(node.Right, result);
        }

        /// <summary>
        /// Deserializes a string to reconstruct a binary tree
        /// </summary>
        public static TreeNode Deserialize(string data)
        {
            var nodes = data.Split(',');
            var index = 0;
            return DeserializeHelper(nodes, ref index);
        }

        private static TreeNode DeserializeHelper(string[] nodes, ref int index)
        {
            if (index >= nodes.Length || nodes[index] == "null")
            {
                index++;
                return null;
            }

            var node = new TreeNode(int.Parse(nodes[index]));
            index++;
            node.Left = DeserializeHelper(nodes, ref index);
            node.Right = DeserializeHelper(nodes, ref index);

            return node;
        }

        /// <summary>
        /// Finds the diameter of a binary tree (longest path between any two nodes)
        /// </summary>
        public static int GetDiameter(TreeNode root)
        {
            int diameter = 0;
            GetDiameterHelper(root, ref diameter);
            return diameter;
        }

        private static int GetDiameterHelper(TreeNode node, ref int diameter)
        {
            if (node == null) return 0;

            int leftHeight = GetDiameterHelper(node.Left, ref diameter);
            int rightHeight = GetDiameterHelper(node.Right, ref diameter);

            diameter = Math.Max(diameter, leftHeight + rightHeight);

            return Math.Max(leftHeight, rightHeight) + 1;
        }

        #endregion
    }
}
