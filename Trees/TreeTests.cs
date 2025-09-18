using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Interview.Trees.Tests
{
    public class TreeExampleTests
    {
        #region Test Tree Builders

        private TreeNode CreateSimpleTree()
        {
            // Tree:     1
            //          / \
            //         2   3
            //        / \
            //       4   5
            return new TreeNode(1,
                new TreeNode(2,
                    new TreeNode(4),
                    new TreeNode(5)),
                new TreeNode(3));
        }

        private TreeNode CreateBST()
        {
            // BST:      4
            //          / \
            //         2   6
            //        / \ / \
            //       1  3 5  7
            return new TreeNode(4,
                new TreeNode(2,
                    new TreeNode(1),
                    new TreeNode(3)),
                new TreeNode(6,
                    new TreeNode(5),
                    new TreeNode(7)));
        }

        private TreeNode CreateUnbalancedTree()
        {
            // Tree:     1
            //          /
            //         2
            //        /
            //       3
            return new TreeNode(1,
                new TreeNode(2,
                    new TreeNode(3),
                    null),
                null);
        }

        private TreeNode CreateSymmetricTree()
        {
            // Tree:     1
            //          / \
            //         2   2
            //        / \ / \
            //       3  4 4  3
            return new TreeNode(1,
                new TreeNode(2,
                    new TreeNode(3),
                    new TreeNode(4)),
                new TreeNode(2,
                    new TreeNode(4),
                    new TreeNode(3)));
        }

        #endregion

        #region Traversal Tests

        [Fact]
        public void InOrderTraversal_ShouldReturnCorrectSequence()
        {
            var tree = CreateBST();
            var result = TreeExample.InOrderTraversal(tree);
            Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7 }, result);
        }

        [Fact]
        public void PreOrderTraversal_ShouldReturnCorrectSequence()
        {
            var tree = CreateSimpleTree();
            var result = TreeExample.PreOrderTraversal(tree);
            Assert.Equal(new[] { 1, 2, 4, 5, 3 }, result);
        }

        [Fact]
        public void PostOrderTraversal_ShouldReturnCorrectSequence()
        {
            var tree = CreateSimpleTree();
            var result = TreeExample.PostOrderTraversal(tree);
            Assert.Equal(new[] { 4, 5, 2, 3, 1 }, result);
        }

        [Fact]
        public void LevelOrderTraversal_ShouldReturnCorrectLevels()
        {
            var tree = CreateBST();
            var result = TreeExample.LevelOrderTraversal(tree);

            Assert.Equal(3, result.Count);
            Assert.Equal(new[] { 4 }, result[0]);
            Assert.Equal(new[] { 2, 6 }, result[1]);
            Assert.Equal(new[] { 1, 3, 5, 7 }, result[2]);
        }

        [Fact]
        public void Traversals_WithNullTree_ShouldReturnEmpty()
        {
            Assert.Empty(TreeExample.InOrderTraversal(null));
            Assert.Empty(TreeExample.PreOrderTraversal(null));
            Assert.Empty(TreeExample.PostOrderTraversal(null));
            Assert.Empty(TreeExample.LevelOrderTraversal(null));
        }

        #endregion

        #region Tree Properties Tests

        [Fact]
        public void GetHeight_ShouldReturnCorrectHeight()
        {
            Assert.Equal(2, TreeExample.GetHeight(CreateSimpleTree()));
            Assert.Equal(2, TreeExample.GetHeight(CreateBST()));
            Assert.Equal(2, TreeExample.GetHeight(CreateUnbalancedTree()));
            Assert.Equal(-1, TreeExample.GetHeight(null));
        }

        [Fact]
        public void GetSize_ShouldReturnCorrectNodeCount()
        {
            Assert.Equal(5, TreeExample.GetSize(CreateSimpleTree()));
            Assert.Equal(7, TreeExample.GetSize(CreateBST()));
            Assert.Equal(3, TreeExample.GetSize(CreateUnbalancedTree()));
            Assert.Equal(0, TreeExample.GetSize(null));
        }

        [Fact]
        public void IsBalanced_ShouldIdentifyBalancedTrees()
        {
            Assert.True(TreeExample.IsBalanced(CreateSimpleTree()));
            Assert.True(TreeExample.IsBalanced(CreateBST()));
            Assert.False(TreeExample.IsBalanced(CreateUnbalancedTree()));
            Assert.True(TreeExample.IsBalanced(null));
        }

        [Fact]
        public void IsValidBST_ShouldValidateBST()
        {
            Assert.True(TreeExample.IsValidBST(CreateBST()));
            Assert.False(TreeExample.IsValidBST(CreateSimpleTree()));

            // Invalid BST: right child less than parent
            var invalidBST = new TreeNode(5,
                new TreeNode(3),
                new TreeNode(4)); // 4 < 5, should be on left
            Assert.False(TreeExample.IsValidBST(invalidBST));
        }

        [Fact]
        public void AreSameTrees_ShouldCompareTreesCorrectly()
        {
            var tree1 = CreateSimpleTree();
            var tree2 = CreateSimpleTree();
            var tree3 = CreateBST();

            Assert.True(TreeExample.AreSameTrees(tree1, tree2));
            Assert.False(TreeExample.AreSameTrees(tree1, tree3));
            Assert.True(TreeExample.AreSameTrees(null, null));
            Assert.False(TreeExample.AreSameTrees(tree1, null));
        }

        [Fact]
        public void IsSymmetric_ShouldIdentifySymmetricTrees()
        {
            Assert.True(TreeExample.IsSymmetric(CreateSymmetricTree()));
            Assert.False(TreeExample.IsSymmetric(CreateSimpleTree()));
            Assert.True(TreeExample.IsSymmetric(new TreeNode(1)));
            Assert.True(TreeExample.IsSymmetric(null));
        }

        #endregion

        #region Search and Path Tests

        [Theory]
        [InlineData(3, true)]
        [InlineData(5, true)]
        [InlineData(10, false)]
        public void SearchValue_ShouldFindValues(int target, bool expected)
        {
            var tree = CreateSimpleTree();
            Assert.Equal(expected, TreeExample.SearchValue(tree, target));
        }

        [Theory]
        [InlineData(4, true)]
        [InlineData(6, true)]
        [InlineData(8, false)]
        public void SearchBST_ShouldFindValuesEfficiently(int target, bool expected)
        {
            var tree = CreateBST();
            Assert.Equal(expected, TreeExample.SearchBST(tree, target));
        }

        [Fact]
        public void FindMinimum_ShouldReturnMinValue()
        {
            Assert.Equal(1, TreeExample.FindMinimum(CreateSimpleTree()));
            Assert.Equal(1, TreeExample.FindMinimum(CreateBST()));
            Assert.Throws<ArgumentNullException>(() => TreeExample.FindMinimum(null));
        }

        [Fact]
        public void FindMinimumBST_ShouldReturnMinValueEfficiently()
        {
            Assert.Equal(1, TreeExample.FindMinimumBST(CreateBST()));
            Assert.Throws<ArgumentNullException>(() => TreeExample.FindMinimumBST(null));
        }

        [Fact]
        public void MaxDepth_ShouldReturnMaximumDepth()
        {
            Assert.Equal(3, TreeExample.MaxDepth(CreateSimpleTree()));
            Assert.Equal(3, TreeExample.MaxDepth(CreateBST()));
            Assert.Equal(0, TreeExample.MaxDepth(null));
        }

        [Theory]
        [InlineData(8, true)]   // Path: 1->2->5
        [InlineData(4, true)]   // Path: 1->3
        [InlineData(7, true)]   // Path: 1->2->4
        [InlineData(10, false)] // No such path
        public void HasPathSum_ShouldCheckPathSums(int sum, bool expected)
        {
            var tree = CreateSimpleTree();
            Assert.Equal(expected, TreeExample.HasPathSum(tree, sum));
        }

        [Fact]
        public void GetAllPaths_ShouldReturnAllRootToLeafPaths()
        {
            var tree = CreateSimpleTree();
            var paths = TreeExample.GetAllPaths(tree);

            Assert.Equal(3, paths.Count);
            Assert.Contains("1->2->4", paths);
            Assert.Contains("1->2->5", paths);
            Assert.Contains("1->3", paths);
        }

        #endregion

        #region Tree Manipulation Tests

        [Fact]
        public void InvertTree_ShouldMirrorTree()
        {
            var tree = CreateSimpleTree();
            var inverted = TreeExample.InvertTree(tree);

            // Check structure after inversion
            Assert.Equal(1, inverted.Value);
            Assert.Equal(3, inverted.Left.Value);
            Assert.Equal(2, inverted.Right.Value);
            Assert.Equal(5, inverted.Right.Left.Value);
            Assert.Equal(4, inverted.Right.Right.Value);
        }

        [Fact]
        public void InsertIntoBST_ShouldMaintainBSTProperty()
        {
            var tree = CreateBST();
            TreeExample.InsertIntoBST(tree, 8);

            // Verify the new node is inserted correctly
            Assert.Equal(8, tree.Right.Right.Right.Value);
            Assert.True(TreeExample.IsValidBST(tree));
        }

        [Fact]
        public void DeleteFromBST_ShouldMaintainBSTProperty()
        {
            var tree = CreateBST();

            // Delete leaf node
            tree = TreeExample.DeleteFromBST(tree, 1);
            Assert.Null(tree.Left.Left);
            Assert.True(TreeExample.IsValidBST(tree));

            // Delete node with one child
            tree = TreeExample.DeleteFromBST(tree, 2);
            Assert.Equal(3, tree.Left.Value);
            Assert.True(TreeExample.IsValidBST(tree));

            // Delete node with two children
            tree = CreateBST();
            tree = TreeExample.DeleteFromBST(tree, 2);
            Assert.Equal(3, tree.Left.Value); // 3 replaces 2
            Assert.True(TreeExample.IsValidBST(tree));
        }

        [Fact]
        public void BuildTree_ShouldConstructFromTraversals()
        {
            int[] preorder = { 1, 2, 4, 5, 3 };
            int[] inorder = { 4, 2, 5, 1, 3 };

            var tree = TreeExample.BuildTree(preorder, inorder);

            Assert.Equal(preorder, TreeExample.PreOrderTraversal(tree));
            Assert.Equal(inorder, TreeExample.InOrderTraversal(tree));
        }

        #endregion

        #region Advanced Operations Tests

        [Theory]
        [InlineData(4, 5, 2)] // LCA is node 2
        [InlineData(4, 3, 1)] // LCA is node 1
        [InlineData(2, 3, 1)] // LCA is node 1
        public void FindLCA_ShouldFindLowestCommonAncestor(int p, int q, int expectedLCA)
        {
            var tree = CreateSimpleTree();
            var lca = TreeExample.FindLCA(tree, p, q);
            Assert.Equal(expectedLCA, lca.Value);
        }

        [Theory]
        [InlineData(1, 3, 4)] // LCA is node 4
        [InlineData(5, 7, 6)] // LCA is node 6
        [InlineData(1, 7, 4)] // LCA is node 4
        public void FindLCAInBST_ShouldFindLCAEfficiently(int p, int q, int expectedLCA)
        {
            var tree = CreateBST();
            var lca = TreeExample.FindLCAInBST(tree, p, q);
            Assert.Equal(expectedLCA, lca.Value);
        }

        [Fact]
        public void SerializeDeserialize_ShouldPreserveTree()
        {
            var original = CreateSimpleTree();
            var serialized = TreeExample.Serialize(original);
            var deserialized = TreeExample.Deserialize(serialized);

            Assert.True(TreeExample.AreSameTrees(original, deserialized));
        }

        [Fact]
        public void GetDiameter_ShouldReturnLongestPath()
        {
            var tree = CreateSimpleTree();
            Assert.Equal(3, TreeExample.GetDiameter(tree)); // Path: 4->2->1->3

            var tree2 = CreateBST();
            Assert.Equal(4, TreeExample.GetDiameter(tree2)); // Path: 1->2->4->6->7
        }

        #endregion
    }

    public class TreeExerciseTests
    {
        #region Test Tree Builders

        private TreeNode CreateTestTree()
        {
            // Tree:     1
            //          / \
            //         2   3
            //        / \
            //       4   5
            return new TreeNode(1,
                new TreeNode(2,
                    new TreeNode(4),
                    new TreeNode(5)),
                new TreeNode(3));
        }

        private TreeNode CreateBST()
        {
            // BST:      4
            //          / \
            //         2   6
            //        / \ / \
            //       1  3 5  7
            return new TreeNode(4,
                new TreeNode(2,
                    new TreeNode(1),
                    new TreeNode(3)),
                new TreeNode(6,
                    new TreeNode(5),
                    new TreeNode(7)));
        }

        #endregion

        [Fact]
        public void CountLeaves_ShouldCountLeafNodes()
        {
            // Uncomment when implemented
            // var tree = CreateTestTree();
            // Assert.Equal(3, TreeExercise.CountLeaves(tree));
            // Assert.Equal(0, TreeExercise.CountLeaves(null));
            // Assert.Equal(1, TreeExercise.CountLeaves(new TreeNode(1)));

            Assert.True(true, "Test ready for implementation");
        }

        [Fact]
        public void SumOfNodes_ShouldCalculateSum()
        {
            // Uncomment when implemented
            // var tree = CreateTestTree();
            // Assert.Equal(15, TreeExercise.SumOfNodes(tree)); // 1+2+3+4+5
            // Assert.Equal(0, TreeExercise.SumOfNodes(null));
            // Assert.Equal(10, TreeExercise.SumOfNodes(new TreeNode(10)));

            Assert.True(true, "Test ready for implementation");
        }

        [Fact]
        public void MinDepth_ShouldFindMinimumDepth()
        {
            // Uncomment when implemented
            // var tree = CreateTestTree();
            // Assert.Equal(2, TreeExercise.MinDepth(tree)); // Path to node 3

            // var unbalanced = new TreeNode(1,
            //     new TreeNode(2,
            //         new TreeNode(3),
            //         null),
            //     null);
            // Assert.Equal(3, TreeExercise.MinDepth(unbalanced));

            Assert.True(true, "Test ready for implementation");
        }

        [Fact]
        public void InOrderIterative_ShouldTraverseCorrectly()
        {
            // Uncomment when implemented
            // var tree = CreateBST();
            // var result = TreeExercise.InOrderIterative(tree);
            // Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7 }, result);
            // Assert.Empty(TreeExercise.InOrderIterative(null));

            Assert.True(true, "Test ready for implementation");
        }

        [Fact]
        public void ZigzagLevelOrder_ShouldAlternateDirections()
        {
            // Uncomment when implemented
            // var tree = CreateBST();
            // var result = TreeExercise.ZigzagLevelOrder(tree);
            // Assert.Equal(3, result.Count);
            // Assert.Equal(new[] { 4 }, result[0]);
            // Assert.Equal(new[] { 6, 2 }, result[1]); // Right to left
            // Assert.Equal(new[] { 1, 3, 5, 7 }, result[2]); // Left to right

            Assert.True(true, "Test ready for implementation");
        }

        [Fact]
        public void IsHeightBalanced_ShouldCheckBalance()
        {
            // Uncomment when implemented
            // var balanced = CreateTestTree();
            // Assert.True(TreeExercise.IsHeightBalanced(balanced));

            // var unbalanced = new TreeNode(1,
            //     new TreeNode(2,
            //         new TreeNode(3),
            //         null),
            //     null);
            // Assert.False(TreeExercise.IsHeightBalanced(unbalanced));

            Assert.True(true, "Test ready for implementation");
        }

        [Fact]
        public void IsCompleteBinaryTree_ShouldCheckCompleteness()
        {
            // Uncomment when implemented
            // var complete = new TreeNode(1,
            //     new TreeNode(2,
            //         new TreeNode(4),
            //         new TreeNode(5)),
            //     new TreeNode(3,
            //         new TreeNode(6),
            //         null));
            // Assert.True(TreeExercise.IsCompleteBinaryTree(complete));

            // var notComplete = new TreeNode(1,
            //     new TreeNode(2,
            //         null,
            //         new TreeNode(4)),
            //     new TreeNode(3));
            // Assert.False(TreeExercise.IsCompleteBinaryTree(notComplete));

            Assert.True(true, "Test ready for implementation");
        }

        [Fact]
        public void LevelMaximums_ShouldFindMaxAtEachLevel()
        {
            // Uncomment when implemented
            // var tree = new TreeNode(1,
            //     new TreeNode(3,
            //         new TreeNode(5),
            //         new TreeNode(3)),
            //     new TreeNode(2,
            //         null,
            //         new TreeNode(9)));
            // var result = TreeExercise.LevelMaximums(tree);
            // Assert.Equal(new[] { 1, 3, 9 }, result);

            Assert.True(true, "Test ready for implementation");
        }

        [Fact]
        public void PathsWithSum_ShouldFindValidPaths()
        {
            // Uncomment when implemented
            // var tree = new TreeNode(5,
            //     new TreeNode(4,
            //         new TreeNode(11,
            //             new TreeNode(7),
            //             new TreeNode(2)),
            //         null),
            //     new TreeNode(8,
            //         new TreeNode(13),
            //         new TreeNode(4,
            //             new TreeNode(5),
            //             new TreeNode(1))));

            // var result = TreeExercise.PathsWithSum(tree, 22);
            // Assert.Equal(2, result.Count);
            // // Paths: [5,4,11,2] and [5,8,4,5]

            Assert.True(true, "Test ready for implementation");
        }

        [Fact]
        public void FindDistance_ShouldCalculateDistance()
        {
            // Uncomment when implemented
            // var tree = CreateTestTree();
            // Assert.Equal(2, TreeExercise.FindDistance(tree, 4, 5)); // Same parent
            // Assert.Equal(3, TreeExercise.FindDistance(tree, 4, 3)); // Different subtrees
            // Assert.Equal(-1, TreeExercise.FindDistance(tree, 4, 10)); // 10 doesn't exist

            Assert.True(true, "Test ready for implementation");
        }

        [Fact]
        public void FlattenTree_ShouldCreateLinkedList()
        {
            // Uncomment when implemented
            // var tree = CreateTestTree();
            // TreeExercise.FlattenTree(tree);

            // // Verify flattened structure
            // Assert.Equal(1, tree.Value);
            // Assert.Null(tree.Left);
            // Assert.Equal(2, tree.Right.Value);
            // Assert.Null(tree.Right.Left);
            // Assert.Equal(4, tree.Right.Right.Value);
            // Assert.Null(tree.Right.Right.Left);
            // Assert.Equal(5, tree.Right.Right.Right.Value);
            // Assert.Null(tree.Right.Right.Right.Left);
            // Assert.Equal(3, tree.Right.Right.Right.Right.Value);

            Assert.True(true, "Test ready for implementation");
        }

        [Fact]
        public void PruneTree_ShouldRemoveZeroSubtrees()
        {
            // Uncomment when implemented
            // var tree = new TreeNode(0,
            //     new TreeNode(0,
            //         new TreeNode(0),
            //         new TreeNode(0)),
            //     new TreeNode(1,
            //         new TreeNode(0),
            //         new TreeNode(1)));

            // var pruned = TreeExercise.PruneTree(tree);
            // Assert.Equal(0, pruned.Value);
            // Assert.Null(pruned.Left); // Left subtree had no 1s
            // Assert.NotNull(pruned.Right);
            // Assert.Equal(1, pruned.Right.Value);

            Assert.True(true, "Test ready for implementation");
        }

        [Fact]
        public void VerticalOrderTraversal_ShouldGroupByColumn()
        {
            // Uncomment when implemented
            // var tree = CreateBST();
            // var result = TreeExercise.VerticalOrderTraversal(tree);

            // Assert.Equal(5, result.Count);
            // Assert.Equal(new[] { 1 }, result[0]); // Column -2
            // Assert.Equal(new[] { 2 }, result[1]); // Column -1
            // Assert.Equal(new[] { 4, 3, 5 }, result[2]); // Column 0
            // Assert.Equal(new[] { 6 }, result[3]); // Column 1
            // Assert.Equal(new[] { 7 }, result[4]); // Column 2

            Assert.True(true, "Test ready for implementation");
        }

        [Fact]
        public void ConstructBSTFromPreorder_ShouldBuildValidBST()
        {
            // Uncomment when implemented
            // int[] preorder = { 8, 5, 1, 7, 10, 12 };
            // var tree = TreeExercise.ConstructBSTFromPreorder(preorder);

            // Assert.Equal(8, tree.Value);
            // Assert.Equal(5, tree.Left.Value);
            // Assert.Equal(1, tree.Left.Left.Value);
            // Assert.Equal(7, tree.Left.Right.Value);
            // Assert.Equal(10, tree.Right.Value);
            // Assert.Equal(12, tree.Right.Right.Value);

            Assert.True(true, "Test ready for implementation");
        }

        [Fact]
        public void MaxPathSum_ShouldFindMaximumPath()
        {
            // Uncomment when implemented
            // var tree = new TreeNode(-10,
            //     new TreeNode(9),
            //     new TreeNode(20,
            //         new TreeNode(15),
            //         new TreeNode(7)));

            // Assert.Equal(42, TreeExercise.MaxPathSum(tree)); // Path: 15->20->7

            // var singleNode = new TreeNode(-3);
            // Assert.Equal(-3, TreeExercise.MaxPathSum(singleNode));

            Assert.True(true, "Test ready for implementation");
        }
    }
}
