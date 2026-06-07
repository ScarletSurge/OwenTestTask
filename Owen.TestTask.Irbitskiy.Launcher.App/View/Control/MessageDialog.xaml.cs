using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Owen.TestTask.Irbitskiy.Launcher.App.View.Control;

/// <summary>
/// 
/// </summary>
public partial class MessageDialog :
    UserControl
{

    #region Constructors

    /// <summary>
    /// 
    /// </summary>
    public MessageDialog()
    {
        InitializeComponent();
    }

    #endregion

    #region Dependency properties

    /// <summary>
    /// 
    /// </summary>
    public static readonly DependencyProperty MessageProperty = DependencyProperty.Register(nameof(Message), typeof(string), typeof(MessageDialog));
    /// <summary>
    /// 
    /// </summary>
    public string Message
    {
        get =>
            (string)GetValue(MessageProperty);

        set =>
            SetValue(MessageProperty, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public static readonly DependencyProperty MessageDialogButtonsProperty = DependencyProperty.Register(nameof(MessageDialogButtons), typeof(MessageBoxButton), typeof(MessageDialog), new PropertyMetadata(MessageBoxButton.OK));
    /// <summary>
    /// 
    /// </summary>
    public MessageBoxButton MessageDialogButtons
    {
        get =>
            (MessageBoxButton)GetValue(MessageDialogButtonsProperty);

        set =>
            SetValue(MessageDialogButtonsProperty, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public static readonly DependencyProperty OKCommandProperty = DependencyProperty.Register(nameof(OKCommand), typeof(ICommand), typeof(MessageDialog));
    /// <summary>
    /// 
    /// </summary>
    public ICommand OKCommand
    {
        get =>
            (ICommand)GetValue(OKCommandProperty);

        set =>
            SetValue(OKCommandProperty, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public static readonly DependencyProperty CancelCommandProperty = DependencyProperty.Register(nameof(CancelCommand), typeof(ICommand), typeof(MessageDialog));
    /// <summary>
    /// 
    /// </summary>
    public ICommand CancelCommand
    {
        get =>
            (ICommand)GetValue(CancelCommandProperty);

        set =>
            SetValue(CancelCommandProperty, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public static readonly DependencyProperty YesCommandProperty = DependencyProperty.Register(nameof(YesCommand), typeof(ICommand), typeof(MessageDialog));
    /// <summary>
    /// 
    /// </summary>
    public ICommand YesCommand
    {
        get =>
            (ICommand)GetValue(YesCommandProperty);

        set =>
            SetValue(YesCommandProperty, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public static readonly DependencyProperty NoCommandProperty = DependencyProperty.Register(nameof(NoCommand), typeof(ICommand), typeof(MessageDialog));
    /// <summary>
    /// 
    /// </summary>
    public ICommand NoCommand
    {
        get =>
            (ICommand)GetValue(NoCommandProperty);

        set =>
            SetValue(NoCommandProperty, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public static readonly DependencyProperty DialogMaxWidthProperty = DependencyProperty.Register(nameof(DialogMaxWidth), typeof(double), typeof(MessageDialog), new PropertyMetadata(500.0));
    /// <summary>
    /// 
    /// </summary>
    public double DialogMaxWidth
    {
        get =>
            (double)GetValue(DialogMaxWidthProperty);

        set =>
            SetValue(DialogMaxWidthProperty, value);
    }

    #endregion

}
