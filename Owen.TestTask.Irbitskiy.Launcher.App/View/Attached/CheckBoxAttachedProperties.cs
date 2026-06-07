using System.Windows;
using System.Windows.Controls;

namespace Owen.TestTask.Irbitskiy.Launcher.App.View.Attached;

/// <summary>
/// 
/// </summary>
public class CheckBoxAttachedProperties:
    CheckBox
{

    #region Attached dependency properties

    /// <summary>
    /// 
    /// </summary>
    public static readonly DependencyProperty BulletWidthProperty = DependencyProperty.RegisterAttached(
        "BulletWidth", typeof(double), typeof(CheckBoxAttachedProperties));

    /// <summary>
    /// 
    /// </summary>
    /// <param name="d"></param>
    /// <returns></returns>
    public static double GetBulletWidth(
        DependencyObject d)
    {
        return (double)d.GetValue(BulletWidthProperty);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="d"></param>
    /// <param name="value"></param>
    public static void SetBulletWidth(
        DependencyObject d,
        double value)
    {
        d.SetValue(BulletWidthProperty, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public static readonly DependencyProperty BulletHeightProperty = DependencyProperty.RegisterAttached(
        "BulletHeight", typeof(double), typeof(CheckBoxAttachedProperties));

    /// <summary>
    /// 
    /// </summary>
    /// <param name="d"></param>
    /// <returns></returns>
    public static double GetBulletHeight(
        DependencyObject d)
    {
        return (double)d.GetValue(BulletHeightProperty);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="d"></param>
    /// <param name="value"></param>
    public static void SetBulletHeight(
        DependencyObject d,
        double value)
    {
        d.SetValue(BulletHeightProperty, value);
    }

    #endregion

}
