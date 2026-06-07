using System;
using System.Globalization;
using System.Windows;

using Owen.TestTask.Irbitskiy.WPF.MVVM.Core;

namespace Owen.TestTask.Irbitskiy.WPF.MVVM.Converter;

/// <summary>
/// 
/// </summary>
public sealed class LogicalCombinatorConverter:
    MultiConverterBase<LogicalCombinatorConverter>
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
        Conjunction,
        
        /// <summary>
        /// 
        /// </summary>
        Disjunction,
        
        /// <summary>
        /// 
        /// </summary>
        Equality,
        
        /// <summary>
        /// 
        /// </summary>
        ExclusiveDisjunction,
        
        /// <summary>
        /// 
        /// </summary>
        MaterialCondition,
        
        /// <summary>
        /// 
        /// </summary>
        ShefferStroke,
        
        /// <summary>
        /// 
        /// </summary>
        PierceArrow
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
            Operators.Conjunction => leftOperand && rightOperand,
            Operators.Disjunction => leftOperand || rightOperand,
            Operators.Equality => leftOperand == rightOperand,
            Operators.ExclusiveDisjunction => leftOperand != rightOperand,
            Operators.MaterialCondition => !leftOperand || rightOperand,
            Operators.ShefferStroke => !(leftOperand && rightOperand),
            Operators.PierceArrow => !(leftOperand || rightOperand),
            _ => throw new ArgumentOutOfRangeException(nameof(parameter))
        };
    }
    
    #endregion
    
}