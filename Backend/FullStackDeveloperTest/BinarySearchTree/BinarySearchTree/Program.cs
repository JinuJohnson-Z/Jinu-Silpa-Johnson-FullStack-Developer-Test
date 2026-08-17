using System;

namespace BinarySearchTree
{
    public class TreeNode
    {
        public TreeNode(int value)
        {
            Value = value;
        }

        public int Value { get; set; }
        public TreeNode? Left { get; set; }
        public TreeNode? Right { get; set; }
    }

    public class BinarySearchTree
    {
        public TreeNode? Root { get; private set; }

        // Insert a value into the tree
        public void Insert(int value)
        {
            Root = InsertNode(Root, value);
        }

        private static TreeNode InsertNode(
            TreeNode? node,
            int value)
        {
            if (node is null)
            {
                return new TreeNode(value);
            }

            if (value < node.Value)
            {
                node.Left = InsertNode(node.Left, value);
            }
            else if (value > node.Value)
            {
                node.Right = InsertNode(node.Right, value);
            }

            // Duplicate values are ignored.
            return node;
        }

        // Search for a value
        public bool Search(int value)
        {
            TreeNode? current = Root;

            while (current is not null)
            {
                if (value == current.Value)
                {
                    return true;
                }

                current = value < current.Value
                    ? current.Left
                    : current.Right;
            }

            return false;
        }

        // Delete a value from the tree
        public void Delete(int value)
        {
            Root = DeleteNode(Root, value);
        }

        private static TreeNode? DeleteNode(
            TreeNode? node,
            int value)
        {
            if (node is null)
            {
                return null;
            }

            if (value < node.Value)
            {
                node.Left = DeleteNode(node.Left, value);
            }
            else if (value > node.Value)
            {
                node.Right = DeleteNode(node.Right, value);
            }
            else
            {
                // Case 1: No left child
                if (node.Left is null)
                {
                    return node.Right;
                }

                // Case 2: No right child
                if (node.Right is null)
                {
                    return node.Left;
                }

                // Case 3: Two children
                // Find the smallest value in the right subtree.
                TreeNode successor =
                    FindMinimum(node.Right);

                node.Value = successor.Value;

                node.Right = DeleteNode(
                    node.Right,
                    successor.Value);
            }

            return node;
        }

        private static TreeNode FindMinimum(TreeNode node)
        {
            TreeNode current = node;

            while (current.Left is not null)
            {
                current = current.Left;
            }

            return current;
        }

        // Print values in sorted order
        public void PrintInOrder()
        {
            PrintInOrder(Root);
            Console.WriteLine();
        }

        private static void PrintInOrder(TreeNode? node)
        {
            if (node is null)
            {
                return;
            }

            PrintInOrder(node.Left);
            Console.Write($"{node.Value} ");
            PrintInOrder(node.Right);
        }
    }

    public static class Program
    {
        public static void Main()
        {
            var tree = new BinarySearchTree();

            int[] values = { 50, 30, 70, 20, 40, 60, 80 };

            foreach (int value in values)
            {
                tree.Insert(value);
            }

            Console.Write("Original tree: ");
            tree.PrintInOrder();

            Console.WriteLine(
                $"Search 40: {tree.Search(40)}");

            Console.WriteLine(
                $"Search 90: {tree.Search(90)}");

            tree.Delete(20);
            Console.Write("After deleting 20: ");
            tree.PrintInOrder();

            tree.Delete(30);
            Console.Write("After deleting 30: ");
            tree.PrintInOrder();

            tree.Delete(50);
            Console.Write("After deleting 50: ");
            tree.PrintInOrder();
        }
    }
}