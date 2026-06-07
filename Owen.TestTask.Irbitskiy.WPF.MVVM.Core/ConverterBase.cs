using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace Owen.TestTask.Irbitskiy.WPF.MVVM.Core;

/// <summary>
/// 
/// </summary>
public abstract class ConverterBase<TConverter>:
    MarkupExtension,
    IValueConverter
        where TConverter:
            class,
            new()
{

    #region Fields

    /// <summary>
    /// 
    /// </summary>
    private static Lazy<TConverter> _instance;

    #endregion

    #region Constructors

    /// <summary>
    /// 
    /// </summary>
    protected ConverterBase()
    {
        _instance = new Lazy<TConverter>(() => new TConverter());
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

    #region System.Windows.Data.IValueConverter implementation

    /// <inheritdoc cref="IValueConverter.Convert" />
    public abstract object Convert(
        object value,
        Type targetType,
        object parameter,
        CultureInfo culture);

    /// <inheritdoc cref="IValueConverter.ConvertBack" />
    public virtual object ConvertBack(
        object value,
        Type targetType,
        object parameter,
        CultureInfo culture)
    {
        throw new InvalidOperationException("Back convertion is not defined");
    }

    #endregion

}