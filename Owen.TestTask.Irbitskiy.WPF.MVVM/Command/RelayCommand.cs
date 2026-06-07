using System.Windows.Input;

namespace Owen.TestTask.Irbitskiy.WPF.MVVM.Command;

/// <summary>
/// 
/// </summary>
public sealed class RelayCommand:
    ICommand
{
    
    #region Fields
    
    /// <summary>
    /// 
    /// </summary>
    private readonly Predicate<object?>? _canExecute;
    
    /// <summary>
    /// 
    /// </summary>
    private readonly Action<object?> _execute;
    
    #endregion
    
    #region Constructors
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="execute"></param>
    /// <param name="canExecute"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public RelayCommand(
        Action<object?> execute,
        Predicate<object?>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }
    
    #endregion
    
    #region System.Windows.Input.ICommand implementation
    
    /// <inheritdoc cref="ICommand.CanExecuteChanged" />
    public event EventHandler? CanExecuteChanged
    {
        add =>
            CommandManager.RequerySuggested += value;
        
        remove =>
            CommandManager.RequerySuggested -= value;
    }
    
    /// <inheritdoc cref="ICommand.CanExecute" />
    public bool CanExecute(
        object? parameter)
    {
        return _canExecute?.Invoke(parameter) ?? true;
    }
    
    /// <inheritdoc cref="ICommand.Execute" />
    public void Execute(
        object? parameter)
    {
        _execute(parameter);
    }
    
    #endregion
    
}