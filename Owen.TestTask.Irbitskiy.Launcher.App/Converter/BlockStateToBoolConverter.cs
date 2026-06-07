using Owen.TestTask.Irbitskiy.Launcher.App.Data;
using System.Globalization;
using System.Windows;

using Owen.TestTask.Irbitskiy.WPF.MVVM.Core;

namespace Owen.TestTask.Irbitskiy.Launcher.App.Converter;

/// <summary>
/// 
/// </summary>
public sealed class BlockStateToBoolConverter:
    ConverterBase<BlockStateToBoolConverter>
{

    #region Owen.TestTask.Irbitskiy.WPF.MVVM.Core.ConverterBase overrides

    /// <inheritdoc cref="Owen.TestTask.Irbitskiy.WPF.MVVM.Core.ConverterBase{TConverter}.Convert(object, Type, object, CultureInfo)" />
    public override object Convert(
        object value,
        Type targetType,
        object parameter,
        CultureInfo culture)
    {
        if (DependencyProperty.UnsetValue.Equals(value))
        {
            return DependencyProperty.UnsetValue;
        }

        if (value is not BlockState blockState)
        {
            throw new ArgumentException("Invalid block state.", nameof(value));
        }

        return blockState == BlockState.Active;
    }

    /// <inheritdoc cref="Owen.TestTask.Irbitskiy.WPF.MVVM.Core.ConverterBase{TConverter}.ConvertBack(object, Type, object, CultureInfo)" />
    public override object ConvertBack(
        object value,
        Type targetType,
        object parameter,
        CultureInfo culture)
    {
        if (DependencyProperty.UnsetValue.Equals(value))
        {
            return DependencyProperty.UnsetValue;
        }

        if (value is not bool blockState)
        {
            throw new ArgumentException("Invalid block state.", nameof(value));
        }

        return blockState
            ? BlockState.Active
            : BlockState.Disabled;
    }

    #endregion

}