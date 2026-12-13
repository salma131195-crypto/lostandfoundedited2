using System.Windows;

namespace lostnfound
{
    public partial class App : Application
    {
        public static LinkedList Phones = new LinkedList();
        public static LinkedList Bags = new LinkedList();
        public static LinkedList Wallets = new LinkedList();
        public static LinkedList Keys = new LinkedList();
        public static LinkedList Other = new LinkedList();
        public static GenericStack<Item> UndoStack = new GenericStack<Item>();
        public static GenericQueue<string> RecentLog = new GenericQueue<string>();

        // بتسجّل العملية في الطابور، وتحتفظ بآخر 5 بس
        public static void Log(string action)
        {
            RecentLog.Enqueue(action);
            if (RecentLog.Count > 5)
                RecentLog.Dequeue();
        }
    }
}