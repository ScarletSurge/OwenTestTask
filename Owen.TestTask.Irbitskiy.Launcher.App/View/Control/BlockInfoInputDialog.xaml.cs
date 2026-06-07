using Owen.TestTask.Irbitskiy.Launcher.App.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Owen.TestTask.Irbitskiy.Launcher.App.View.Control;

/// <summary>
/// 
/// </summary>
public partial class BlockInfoInputDialog:
    UserControl
{

    #region Constructors

    /// <summary>
    /// 
    /// </summary>
    public BlockInfoInputDialog()
    {
        InitializeComponent();
    }

    #endregion

    #region Dependency properties

    /// <summary>
    /// 
    /// </summary>
    public static readonly DependencyProperty BlockToAddNameProperty = DependencyProperty.Register(nameof(BlockToAddName), typeof(string), typeof(BlockInfoInputDialog), new PropertyMetadata(string.Empty));
    /// <summary>
    /// 
    /// </summary>
    public string BlockToAddName
    {
        get =>
            (string)GetValue(BlockToAddNameProperty);

        set =>
            SetValue(BlockToAddNameProperty, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public static readonly DependencyProperty BlockToAddTypeProperty = DependencyProperty.Register(nameof(BlockToAddType), typeof(BlockType), typeof(BlockInfoInputDialog));
    /// <summary>
    /// 
    /// </summary>
    public BlockType BlockToAddType
    {
        get =>
            (BlockType)GetValue(BlockToAddTypeProperty);

        set =>
            SetValue(BlockToAddTypeProperty, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public static readonly DependencyProperty BlockToAddXCoordProperty = DependencyProperty.Register(nameof(BlockToAddXCoord), typeof(double), typeof(BlockInfoInputDialog));
    public double BlockToAddXCoord
    {
        get =>
            (double)GetValue(BlockToAddXCoordProperty);

        set =>
            SetValue(BlockToAddXCoordProperty, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public static readonly DependencyProperty BlockToAddYCoordProperty = DependencyProperty.Register(nameof(BlockToAddYCoord), typeof(double), typeof(BlockInfoInputDialog));
    public double BlockToAddYCoord
    {
        get =>
            (double)GetValue(BlockToAddYCoordProperty);

        set =>
            SetValue(BlockToAddYCoordProperty, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public static readonly DependencyProperty AcceptCommandProperty = DependencyProperty.Register(nameof(AcceptCommand), typeof(ICommand), typeof(BlockInfoInputDialog));
    /// <summary>
    /// 
    /// </summary>
    public ICommand AcceptCommand
    {
        get =>
            (ICommand)GetValue(AcceptCommandProperty);

        set =>
            SetValue(AcceptCommandProperty, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public static readonly DependencyProperty CancelCommandProperty = DependencyProperty.Register(nameof(CancelCommand), typeof(ICommand), typeof(BlockInfoInputDialog));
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
    public static readonly DependencyProperty DialogMaxWidthProperty = DependencyProperty.Register(nameof(DialogMaxWidth), typeof(double), typeof(BlockInfoInputDialog), new PropertyMetadata(500.0));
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

    /// <summary>
    /// 
    /// </summary>
    public static readonly DependencyProperty DialogMaxHeightProperty = DependencyProperty.Register(nameof(DialogMaxHeight), typeof(double), typeof(BlockInfoInputDialog), new PropertyMetadata(500.0));
    /// <summary>
    /// 
    /// </summary>
    public double DialogMaxHeight
    {
        get =>
            (double)GetValue(DialogMaxHeightProperty);

        set =>
            SetValue(DialogMaxHeightProperty, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public static readonly DependencyProperty ErrorMessageProperty = DependencyProperty.Register(nameof(ErrorMessage), typeof(string), typeof(BlockInfoInputDialog));
    /// <summary>
    /// 
    /// </summary>
    public string ErrorMessage
    {
        get =>
            (string)GetValue(ErrorMessageProperty);

        set =>
            SetValue(ErrorMessageProperty, value);
    }

    #endregion

}