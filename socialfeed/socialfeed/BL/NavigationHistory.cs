using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace socialfeed.BL
{
    public static class NavigationHistory
    {
        private static Stack<Form> formStack = new Stack<Form>();

        public static void Push(Form form)
        {
            formStack.Push(form);
        }

        public static Form Pop()
        {
            return formStack.Count > 0 ? formStack.Pop() : null;
        }

        public static bool CanGoBack => formStack.Count > 0;
    }
}
