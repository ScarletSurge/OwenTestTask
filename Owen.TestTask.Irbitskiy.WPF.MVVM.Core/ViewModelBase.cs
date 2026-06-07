using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Owen.TestTask.Irbitskiy.WPF.MVVM.Core;

/// <summary>
/// 
/// </summary>
public class ViewModelBase:
    INotifyPropertyChanged
{

    #region Methods

    /// <summary>
    /// 
    /// </summary>
    /// <param name="propertyName"></param>
    protected void OnPropertyChanged(
        string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="propertiesNames"></param>
    protected void OnPropertiesChanged(
        params string[] propertiesNames)
    {
        foreach (var propertyName in propertiesNames ?? Enumerable.Empty<string>())
        {
            OnPropertyChanged(propertyName);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="field"></param>
    /// <param name="fieldNewValue"></param>
    /// <param name="propertyName"></param>
    /// <typeparam name="T"></typeparam>
    protected bool SetProperty<T>(
        ref T field,
        T fieldNewValue,
        [CallerMemberName] string propertyName = null)
    {
        if (ReferenceEquals(field, fieldNewValue) ||
            EqualityComparer<T>.Default.Equals(field, fieldNewValue))
        {
            return false;
        }

        field = fieldNewValue;
        OnPropertyChanged(propertyName);

        return true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="field"></param>
    /// <param name="fieldNewValue"></param>
    /// <param name="equalityComparer"></param>
    /// <param name="propertyName"></param>
    /// <typeparam name="T"></typeparam>
    protected bool SetProperty<T>(
        ref T field,
        T fieldNewValue,
        IEqualityComparer<T>? equalityComparer,
        [CallerMemberName] string propertyName = null)
    {
        if (ReferenceEquals(field, fieldNewValue) || equalityComparer.Equals(field, fieldNewValue))
        {
            return false;
        }

        field = fieldNewValue;
        OnPropertyChanged(propertyName);

        return true;
    }

    #endregion

    #region System.ComponentModel.INotifyPropertyChanged implementation

    /// <inheritdoc cref="INotifyPropertyChanged.PropertyChanged" />
    public event PropertyChangedEventHandler PropertyChanged;

    #endregion

}