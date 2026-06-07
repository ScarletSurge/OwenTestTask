using System.Collections;
using System.Globalization;
using System.Windows;

using Owen.TestTask.Irbitskiy.WPF.MVVM.Core;

namespace Owen.TestTask.Irbitskiy.WPF.MVVM.Converter;

/// <summary>
/// 
/// </summary>
public sealed class EqualityCombinatorConverter:
    MultiConverterBase<EqualityCombinatorConverter>
{
    
    #region Nested
    
    /// <summary>
    /// 
    /// </summary>
    public enum Operator
    {
        /// <summary>
        /// 
        /// </summary>
        EqualByRef,
        /// <summary>
        /// 
        /// </summary>
        NotEqualByRef,
        /// <summary>
        /// 
        /// </summary>
        EqualByVal,
        /// <summary>
        /// 
        /// </summary>
        NotEqualByVal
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
        if (parameter is not Operator @operator)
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
            Operator.EqualByRef => ReferenceEquals(leftOperand, rightOperand),
            Operator.NotEqualByRef => !ReferenceEquals(leftOperand, rightOperand),
            Operator.EqualByVal => leftOperand.Equals(rightOperand),
            Operator.NotEqualByVal => !leftOperand.Equals(rightOperand),
            _ => throw new ArgumentOutOfRangeException(nameof(parameter))
        };
    }
    
    #endregion
    
}