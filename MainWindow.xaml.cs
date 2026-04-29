using MagicUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace Demo452
{
    public class Person
    {
        public string Name { get; private set; }
        public int Age { get; private set; }
        public string Country { get; private set; }
        public Person(string name, int age, string country) 
        {
            Name = name;
            Age = age;
            Country = country;
        }

        public override string ToString()
        {
            return $"{Name} ({Age}, {Country})";
        }
    }
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var people = new List<Person>
            {
                new Person("AutoCompleteComboBox", 30, "USA"),
                new Person("Alice", 30, "USA"),
                new Person("Bob", 25, "UK"),
                new Person("Charlie", 35, "Canada"),
                new Person("David", 28, "Australia"),
                new Person("Eve", 22, "Germany"),
                new Person("Frank", 40, "France"),
                new Person("Grace", 27, "Italy"),
                new Person("Hank", 32, "Spain"),
                new Person("Ivy", 29, "Netherlands"),
                new Person("Jack", 31, "Sweden"),
                new Person("Karen", 26, "Norway"),
                new Person("Leo", 33, "Denmark"),
                new Person("Mia", 24, "Finland"),
                new Person("Nina", 38, "Switzerland")
            };
            txtSearch.SearchFunc = (query) =>
            {
                return people.Where(p => p.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);
            };

            autoCombo.ItemsSource = people;

            foreach (IconOutlineType item in Enum.GetValues(typeof(IconOutlineType)))
            {
                if (item == IconOutlineType.None) continue;
                IconOutline iconPack = new IconOutline();
                iconPack.Type = item;
                iconPack.ToolTip = item.ToString();

                pnlIcons.Children.Add(iconPack);
            }
        }

        private void OnLogin(object sender, RoutedEventArgs e)
        {
            MessageDialog.Show("This is a message dialog!", "Title", MessageDialogButtons.OKCancel, MessageDialogIcon.None);
        }

        private void OpenModal(object sender, RoutedEventArgs e)
        {
            modal.IsOpen = !modal.IsOpen;
        }
    }
}
