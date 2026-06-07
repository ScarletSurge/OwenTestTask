using System.Globalization;
using System.Windows;
using System.Windows.Media;

using Owen.TestTask.Irbitskiy.WPF.MVVM.Core;

namespace Owen.TestTask.Irbitskiy.Launcher.App.Converter;

/// <summary>
/// 
/// </summary>
internal sealed class CheckBoxSizeToMarkPolygonConverter:
    MultiConverterBase<CheckBoxSizeToMarkPolygonConverter>
{

    #region Fields

    /// <summary>
    /// 
    /// </summary>
    private static readonly (double, double)[] _pointsCoefficients =
    {
        (0.1, 0.5),
        (0.5, 0.9),
        (0.9, 0.1),
        (0.5, 0.625)
    };

    #endregion

    #region Owen.TestTask.Irbitskiy.WPF.MVVM.Core.Converter.MultiConverterBase<CheckBoxSizeToMarkPolygonConverter> overrides

    /// <inheritdoc cref="MultiConverterBase{TValueConverter}.Convert(object, Type, object?, CultureInfo)" />
    public override object? Convert(
        object[] values,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (values.Length != 2 || values.Any(x => x is null || x.Equals(DependencyProperty.UnsetValue)))
        {
            return DependencyProperty.UnsetValue;
        }

        if (values[0] is not double width)
        {
            return DependencyProperty.UnsetValue;
        }

        if (values[1] is not double height)
        {
            return DependencyProperty.UnsetValue;
        }

        return new PointCollection(_pointsCoefficients.Select(pc => new Point(width * pc.Item1, height * pc.Item2)));
    }

    #endregion

}