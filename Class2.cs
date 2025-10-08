using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_7._3._1
{
    public class BianaryTree
    {
        public TreeNode? Root { get; set; }
        public BianaryTree(TreeNode? root = null)
        {
            this.Root = root;
        }
        TreeNode? SearchBST(TreeNode? root, int val)
        {
            if (root == null || root.val == val)
                return root;
            return val < root.val ? SearchBST(root.Left, val) : SearchBST(root.Right, val);
        }
    }
}
