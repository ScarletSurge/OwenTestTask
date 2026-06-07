using System.Globalization;
using System.Windows;

using Owen.TestTask.Irbitskiy.WPF.MVVM.Core;

namespace Owen.TestTask.Irbitskiy.WPF.MVVM.Converter;

/// <summary>
/// 
/// </summary>
public sealed class FromNullConverter:
    MultiConverterBase<FromNullConverter>
{

    #region Owen.TestTask.Irbitskiy.WPF.MVVM.Core.MultiConverterBase overrides

    /// <inheritdoc cref="MultiConverterBase{TMultiConverter}.Convert" />
    public override object Convert(
        object[] values,
        Type targetType,
        object parameter,
        CultureInfo culture)
    {
        if (values.Length != 3)
        {
            throw new ArgumentException("Invalid values count.", nameof(values));
        }
        
        if (values[0] == DependencyProperty.UnsetValue)
        {
            return DependencyProperty.UnsetValue;
        }
        
        return values[0] is null
            ? values[1]
            : values[2];
    }
    
    #endregion
    
}