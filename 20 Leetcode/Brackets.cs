using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20_Leetcode
{
    public class Brackets
    {
        public static bool isValid(string s)
        {
            Stack<char> stack1 = new Stack<char>();

            foreach (char c in s) {
                if (c == '(')
                {
                    stack1.Push(')');
                }
                else if (c == '[')
                {
                    stack1.Push(']');
                }
                else if (c == '{')
                {
                    stack1.Push('}');
                }

                else if (stack1.Count==0 || stack1.Pop() != c)
                {
                    return false;
                }

            }
            return stack1.Count==0;
        }

    }
}
