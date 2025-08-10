using System.Configuration;
using System.Windows.Controls;
using System.Windows.Navigation;

using StudentInfoSystem.UI.Views.Pages;

namespace StudentInfoSystem.UI.Services
{
    public class NavigationService
    {
        private readonly Frame _frame;
        private readonly Dictionary<string, Type> _pages = new();

        public NavigationService(Frame frame)
        {
            _frame = frame;
            RegisterPages();
        }

        private void RegisterPages()
        {
            _pages.Add("Overview", typeof(OverviewPage));
            //_pages.Add("Management", typeof(StudentManagementPage));
            //_pages.Add("Search", typeof(SearchPage));
            //_pages.Add("Statistics", typeof(StatisticsPage));
            //_pages.Add("Settings", typeof(SettingsPage));
        }

        public void NavigateTo(string pageKey)
        {
            if (_pages.TryGetValue(pageKey, out var pageType))
            {
                _frame.Navigate(Activator.CreateInstance(pageType));
            }
        }

        public void NavigateTo(string pageKey, object parameter)
        {
            if (_pages.TryGetValue(pageKey, out var pageType))
            {
                _frame.Navigate(Activator.CreateInstance(pageType, parameter));
            }
        }

        public void GoBack()
        {
            if (_frame.CanGoBack)
            {
                _frame.GoBack();
            }
        }
    }
}