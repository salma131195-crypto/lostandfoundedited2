using System.Windows;
using System.Windows.Input;
using System;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;

namespace lostnfound
{
    public partial class MainWindow : Window
    {
        private GenericStack<Item> undoStack = new GenericStack<Item>();
        private GenericQueue<Item> reviewQueue = new GenericQueue<Item>();
        string currentFilter = "All";




        public MainWindow()
        {
            InitializeComponent();
            ShowCards();
        }

        void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddItemWindow w = new AddItemWindow();
            w.Owner = this;
            w.ShowDialog();
            ShowCards();
        }


        List<Item> CollectItems(LinkedList list)
        {
            List<Item> items = new List<Item>();
            Node current = list.Head;
            while (current != null)
            {
                items.Add(current.Data);
                current = current.Next;
            }
            return items;
        }

        // بتجمع الأغراض من القوايم الخمسة وتعرضهم كروت
        void ShowCards()
        {
            List<Item> all = new List<Item>();

            if (currentFilter == "All" || currentFilter == "Phones")
                all.AddRange(CollectItems(App.Phones));
            if (currentFilter == "All" || currentFilter == "Bags")
                all.AddRange(CollectItems(App.Bags));
            if (currentFilter == "All" || currentFilter == "Wallets")
                all.AddRange(CollectItems(App.Wallets));
            if (currentFilter == "All" || currentFilter == "Keys")
                all.AddRange(CollectItems(App.Keys));
            if (currentFilter == "All" || currentFilter == "Other")
                all.AddRange(CollectItems(App.Other));

            cardsList.ItemsSource = null;
            cardsList.ItemsSource = all;
        }






        void btnFilter_Click(object sender, RoutedEventArgs e)
        {
            Button clicked = (Button)sender;
            currentFilter = clicked.Content.ToString()!;
            ShowCards();
        }







        // لما تدوسي Move to update page في أي كارت
        void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            Button b = (Button)sender;
            Item item = (Item)b.DataContext;     // الغرض بتاع الكارت اللي دوستي عليه

            ItemDetailsWindow w = new ItemDetailsWindow(item);
            w.Owner = this;
            w.ShowDialog();

            ShowCards();                          // نحدّث الكروت بعد ما الصفحة تتقفل
        }

        void btnUndoRemove_Click(object sender, RoutedEventArgs e)
        {
            if (App.UndoStack.IsEmpty())
            {
                MessageBox.Show("Nothing to undo.");
                return;
            }

            Item last = App.UndoStack.Pop()!;

            switch (last.Category)
            {
                case "Phones": App.Phones.AddLast(last); break;
                case "Bags": App.Bags.AddLast(last); break;
                case "Wallets": App.Wallets.AddLast(last); break;
                case "Keys": App.Keys.AddLast(last); break;
                case "Other":
                case "Others": App.Other.AddLast(last); break;
            }

            ShowCards();
        }
        void btnRecent_Click(object sender, RoutedEventArgs e)
        {
            if (App.RecentLog.IsEmpty())
            {
                MessageBox.Show("No recent operations yet.");
                return;
            }

            MessageBox.Show("Last operations (oldest first):\n\n" +
                            string.Join("\n", App.RecentLog.GetAllItems()));
        }









    }


}