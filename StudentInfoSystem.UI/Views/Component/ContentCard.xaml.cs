using System.Windows;
using System.Windows.Controls;

namespace StudentInfoSystem.UI.Views.Component;

public partial class ContentCard : UserControl
{
    public ContentCard()
    {
        InitializeComponent();
    }

    #region 依赖属性

    // 标题文本依赖属性
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register("Title", typeof(string), typeof(ContentCard),
            new PropertyMetadata("内容标题", OnTitleChanged));

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    private static void OnTitleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ContentCard card)
        {
            card.TitleText.Text = e.NewValue as string ?? "内容标题";
        }
    }

    // 占位符文本依赖属性
    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register("Placeholder", typeof(string), typeof(ContentCard),
            new PropertyMetadata("请选择功能", OnPlaceholderChanged));

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    private static void OnPlaceholderChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ContentCard card)
        {
            card.PlaceholderText.Text = e.NewValue as string ?? "请选择功能";
        }
    }

    // 内容依赖属性
    public static readonly DependencyProperty ContentProperty =
        DependencyProperty.Register("Content", typeof(object), typeof(ContentCard),
            new PropertyMetadata(null, OnContentChanged));

    public object Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    private static void OnContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ContentCard card)
        {
            if (e.NewValue != null)
            {
                card.ContentHost.Content = e.NewValue;
                card.ContentHost.Visibility = Visibility.Visible;
                card.PlaceholderText.Visibility = Visibility.Collapsed;
            }
            else
            {
                card.ContentHost.Visibility = Visibility.Collapsed;
                card.PlaceholderText.Visibility = Visibility.Visible;
            }
        }
    }

    #endregion
}