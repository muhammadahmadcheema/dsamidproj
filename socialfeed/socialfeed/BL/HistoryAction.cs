using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace socialfeed.BL
{
    public enum HistoryActionType
    {
        ViewComments,
        LikeToggle,
        DeletePost  // Added DeletePost action type
    }

    public class HistoryAction
    {
        public HistoryActionType ActionType { get; set; }
        public int PostId { get; set; }
        public object Extra { get; set; } // Example: previous like state
    }

    public static class HistoryManager
    {
        public static Stack<HistoryAction> Stack { get; } = new Stack<HistoryAction>();

        public static void Push(HistoryAction action) => Stack.Push(action);

        public static HistoryAction Pop() =>
            Stack.Count == 0 ? null : Stack.Pop();
    }
}
