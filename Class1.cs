using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_7._3._1
{
   public class TreeNode
    {
        public int val;
        public TreeNode? Left { get; set; }
        public TreeNode? Right { get; set; }
        

        public TreeNode(int value, TreeNode? left = null, TreeNode? Right = null)
        {
            this.val = value;
            this.Left = left;
            this.Right = Right;
        }

    }
}
