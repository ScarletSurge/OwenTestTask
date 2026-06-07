using System.Globalization;
using System.Windows;

using Owen.TestTask.Irbitskiy.WPF.MVVM.Core;

namespace Owen.TestTask.Irbitskiy.WPF.MVVM.Converter;

/// <summary>
/// 
/// </summary>
public sealed class ComparisonCombinatorConverter:
    MultiConverterBase<ComparisonCombinatorConverter>
{
    
    #region Nested
    
    /// <summary>
    /// 
    /// </summary>
    public enum Operators
    {
        /// <summary>
        /// 
        /// </summary>
        LowerThan,
        
        /// <summary>
        /// 
        /// </summary>
        LowerThanOrEqualTo,
        
        /// <summary>
        /// 
        /// </summary>
        GreaterThan,
        
        /// <summary>
        /// 
        /// </summary>
        GreaterThanOrEqualTo
    }

    #endregion

    #region Owen.TestTask.Irbitskiy.WPF.MVVM.Core.MultiConverterBase overrides

    /// <inheritdoc cref="MultiConverterBase{TMultiConverter}.Convert" />
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public override object Convert(
        object[] values,
        Type targetType,
        object parameter,
        CultureInfo culture)
    {
        if (parameter is not Operators @operator)
        {
            throw new ArgumentException("Invalid parameter.", nameof(parameter));
        }
        
        if (values.Length != 2)
        {
            throw new ArgumentException("Invalid values count.", nameof(values));
        }
        
        if (values[0] == DependencyProperty.UnsetValue || values[1] == DependencyProperty.UnsetValue)
        {
            return DependencyProperty.UnsetValue;
        }
        
        var (leftOperand, rightOperand) = ((dynamic)values[0], (dynamic)values[1]);
        
        return @operator switch
        {
            Operators.LowerThan => leftOperand.CompareTo(rightOperand) < 0,
            Operators.LowerThanOrEqualTo => leftOperand.CompareTo(rightOperand) <= 0,
            Operators.GreaterThan => leftOperand.CompareTo(rightOperand) > 0,
            Operators.GreaterThanOrEqualTo => leftOperand.CompareTo(rightOperand) >= 0,
            _ => throw new ArgumentOutOfRangeException(nameof(parameter))
        };
    }
    
    #endregion
    
}