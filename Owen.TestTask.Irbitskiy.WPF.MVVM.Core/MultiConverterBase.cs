using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace Owen.TestTask.Irbitskiy.WPF.MVVM.Core;

/// <summary>
/// 
/// </summary>
public abstract class MultiConverterBase<TMultiConverter>:
    MarkupExtension,
    IMultiValueConverter
        where TMultiConverter:
            class,
            new()
{

    #region Fields

    /// <summary>
    /// 
    /// </summary>
    private static Lazy<TMultiConverter> _instance;

    #endregion

    #region Constructors

    /// <summary>
    /// 
    /// </summary>
    protected MultiConverterBase()
    {
        _instance = new Lazy<TMultiConverter>(() => new TMultiConverter());
    }

    #endregion

    #region System.Windows.Markup.MarkupExtension overrides

    /// <inheritdoc cref="MarkupExtension.ProvideValue" />
    public sealed override object ProvideValue(
        IServiceProvider serviceProvider)
    {
        return _instance.Value;
    }

    #endregion

    #region System.Windows.Data.IMultiValueConverter implementation

    /// <inheritdoc cref="IValueConverter.Convert" />
    public abstract object Convert(
        object[] values,
        Type targetType,
        object parameter,
        CultureInfo culture);

    /// <inheritdoc cref="IValueConverter.ConvertBack" />
    public virtual object[] ConvertBack(
        object value,
        Type[] targetTypes,
        object parameter,
        CultureInfo culture)
    {
        throw new InvalidOperationException("Back convertion is not defined");
    }

    #endregion

}