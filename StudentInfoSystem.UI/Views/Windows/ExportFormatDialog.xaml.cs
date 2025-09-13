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
// ExportFormatDialog.xaml.cs
public partial class ExportFormatDialog : Window
{
    public ExportFormat? SelectedFormat { get; private set; }

    public ExportFormatDialog()
    {
        InitializeComponent();
        Loaded += (s, e) => {
            // 设置初始焦点
            CancelButton.Focus();
        };
    }

    private void SelectFormat(ExportFormat format)
    {
        SelectedFormat = format;
        DialogResult = true;
        Close();
    }

    private void SQLiteButton_Click(object sender, RoutedEventArgs e) => SelectFormat(ExportFormat.SQLite);
    private void SQLServerButton_Click(object sender, RoutedEventArgs e) => SelectFormat(ExportFormat.SQLServer);
    private void MySQLButton_Click(object sender, RoutedEventArgs e) => SelectFormat(ExportFormat.MySQL);
    private void CSVButton_Click(object sender, RoutedEventArgs e) => SelectFormat(ExportFormat.CSV);
    private void JSONButton_Click(object sender, RoutedEventArgs e) => SelectFormat(ExportFormat.JSON);

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
