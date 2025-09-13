using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace StudentInfoSystem.UI.Views.Dialog;

// ProgressDialog.xaml.cs
public partial class ProgressDialog : Window
{
    public string Message
    {
        get => MessageText.Text;
        set => MessageText.Text = value;
    }

    public ProgressDialog()
    {
        InitializeComponent();
    }
}