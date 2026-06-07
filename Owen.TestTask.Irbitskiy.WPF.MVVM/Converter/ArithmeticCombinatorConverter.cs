using System.Globalization;
using System.Windows;

using Owen.TestTask.Irbitskiy.WPF.MVVM.Core;

namespace Owen.TestTask.Irbitskiy.WPF.MVVM.Converter;

/// <summary>
/// 
/// </summary>
public sealed class ArithmeticCombinatorConverter:
    MultiConverterBase<ArithmeticCombinatorConverter>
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
        Addition,
        
        /// <summary>
        /// 
        /// </summary>
        Subtraction,
        
        /// <summary>
        /// 
        /// </summary>
        Multiplication,
        
        /// <summary>
        /// 
        /// </summary>
        Division,
        
        /// <summary>
        /// 
        /// </summary>
        DivisionWithRemainder
    }

    #endregion

    #region Owen.TestTask.Irbitskiy.WPF.MVVM.Core.MultiConverterBase overrides

    /// <inheritdoc cref="MultiConverterBase{TMultiConverter}.Convert" />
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
            Operators.Addition => leftOperand + rightOperand,
            Operators.Subtraction => leftOperand - rightOperand,
            Operators.Multiplication => leftOperand * rightOperand, 
            Operators.Division => leftOperand / rightOperand,
            Operators.DivisionWithRemainder => leftOperand % rightOperand,
            _ => throw new ArgumentOutOfRangeException(nameof(parameter))
        };
    }
    
    #endregion
    
}