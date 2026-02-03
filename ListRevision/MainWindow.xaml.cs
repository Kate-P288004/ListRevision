using System.Collections.Generic;
using System.Windows;

namespace ListRevision
{
    public partial class MainWindow : Window
    {

        // create a list of students 
        private List<string> students = new List<string>(); 

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnAddStudent_Click(object sender, RoutedEventArgs e)
        {
            string name = txtStudentName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Enter a student name.");
                txtStudentName.Focus();
                return;
            }

            students.Add(name);
            txtStudentName.Clear();
            txtStudentName.Focus();
        }

        private void btnShowList_Click(object sender, RoutedEventArgs e)
        {
            lstStudents.Items.Clear();

            foreach (string person in students)
            {
                lstStudents.Items.Add(person);
            }
        }

        private void btnSortAZ_Click(object sender, RoutedEventArgs e)
        {
            students.Sort();
            btnShowList_Click(sender, e); 
        }

        private void btnSortZA_Click(object sender, RoutedEventArgs e)
        {
            students.Sort();
            students.Reverse();
            btnShowList_Click(sender, e); 
        }

        private void btnRemoveStudent_Click(object sender, RoutedEventArgs e)
        {
            string name = txtStudentName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Type name to remove.");
                txtStudentName.Focus();
                return;
            }

            bool removed = students.Remove(name);

            if (!removed)
            {
                MessageBox.Show("No name found.");
            }

            txtStudentName.Clear();
            txtStudentName.Focus();
            btnShowList_Click(sender, e); 
        }
    }
}
