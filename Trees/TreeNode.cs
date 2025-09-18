using System;
using System.Collections.Generic;

namespace Interview.Trees
{
    /// <summary>
    /// Basic binary tree node structure
    /// </summary>
    public class TreeNode
    {
        public int Value { get; set; }
        public TreeNode Left { get; set; }
        public TreeNode Right { get; set; }

        public TreeNode(int value)
        {
            Value = value;
            Left = null;
            Right = null;
        }

        public TreeNode(int value, TreeNode left, TreeNode right)
        {
            Value = value;
            Left = left;
            Right = right;
        }
    }

    /// <summary>
    /// Generic tree node that can hold any type of value
    /// </summary>
    public class TreeNode<T>
    {
        public T Value { get; set; }
        public TreeNode<T> Left { get; set; }
        public TreeNode<T> Right { get; set; }

        public TreeNode(T value)
        {
            Value = value;
            Left = null;
            Right = null;
        }

        public TreeNode(T value, TreeNode<T> left, TreeNode<T> right)
        {
            Value = value;
            Left = left;
            Right = right;
        }
    }

    /// <summary>
    /// N-ary tree node (can have multiple children)
    /// </summary>
    public class NaryTreeNode
    {
        public int Value { get; set; }
        public List<NaryTreeNode> Children { get; set; }

        public NaryTreeNode(int value)
        {
            Value = value;
            Children = new List<NaryTreeNode>();
        }

        public NaryTreeNode(int value, List<NaryTreeNode> children)
        {
            Value = value;
            Children = children ?? new List<NaryTreeNode>();
        }
    }

    /// <summary>
    /// Binary Search Tree Node with parent reference
    /// </summary>
    public class BSTNode
    {
        public int Value { get; set; }
        public BSTNode Left { get; set; }
        public BSTNode Right { get; set; }
        public BSTNode Parent { get; set; }

        public BSTNode(int value)
        {
            Value = value;
            Left = null;
            Right = null;
            Parent = null;
        }

        public BSTNode(int value, BSTNode parent)
        {
            Value = value;
            Left = null;
            Right = null;
            Parent = parent;
        }
    }
}
