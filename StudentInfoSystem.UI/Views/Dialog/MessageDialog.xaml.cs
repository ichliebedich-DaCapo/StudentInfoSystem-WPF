using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace StudentInfoSystem.UI.Views.Dialog
{
    // MessageDialog.xaml.cs
    public partial class MessageDialog : Window
    {
        public string Message
        {
            get => MessageText.Text;
            set => MessageText.Text = value;
        }

        public PackIconKind Icon
        {
            get => MessageIcon.Kind;
            set => MessageIcon.Kind = value;
        }

        public MessageDialog()
        {
            InitializeComponent();
        }

        private void OKButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }
    }
}
