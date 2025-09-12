// StudentInfoSystem.UI/Views/Windows/StudentEditDialog.xaml.cs
using System.Windows;
using StudentInfoSystem.UI.ViewModels.Windows;

namespace StudentInfoSystem.UI.Views.Windows
{
    public partial class StudentEditDialog : Window
    {
        public StudentEditDialog()
        {
            InitializeComponent();
            DataContext = new StudentEditViewModel();
        }

        public StudentEditDialog(StudentInfoSystem.Core.Models.Student student)
        {
            InitializeComponent();
            DataContext = new StudentEditViewModel(student);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}