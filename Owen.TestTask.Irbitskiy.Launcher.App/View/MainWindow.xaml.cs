using System.Windows;

using Owen.TestTask.Irbitskiy.Launcher.App.ViewModel;

namespace Owen.TestTask.Irbitskiy.Launcher.App.View;

/// <summary>
/// 
/// </summary>
public partial class MainWindow:
    Window
{

    #region Constructors

    /// <summary>
    /// 
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();

        DataContext = new MainWindowViewModel(this);
    }

    #endregion

}