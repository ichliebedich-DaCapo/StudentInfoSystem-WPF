using StudentInfoSystem.Core.Models;
using StudentInfoSystem.UI.ViewModels;
using System;
using System.Windows.Controls;
using System.Windows.Data;

namespace StudentInfoSystem.UI.Views.Pages
{
    public partial class SettingsView : UserControl
    {
        public SettingsView(AppSettings settings)
        {
            InitializeComponent();
            DataContext = new SettingsViewModel(settings);
        }
    }
}