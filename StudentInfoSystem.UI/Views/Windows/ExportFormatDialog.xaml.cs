using StudentInfoSystem.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace StudentInfoSystem.UI.Views.Windows;

// ExportFormatDialog.xaml.cs
public partial class ExportFormatDialog : Window
{
    public ExportFormat? SelectedFormat { get; private set; }

    public ExportFormatDialog()
    {
        InitializeComponent();
    }

    private void FormatButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is ExportFormat format)
        {
            SelectedFormat = format;
            DialogResult = true;
            Close();
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
