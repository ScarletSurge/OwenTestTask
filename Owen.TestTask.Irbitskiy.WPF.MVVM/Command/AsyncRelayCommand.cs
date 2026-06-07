using JetBrains.Annotations;
using System.Windows.Input;

namespace Owen.TestTask.Irbitskiy.WPF.MVVM.Command;

/// <summary>
/// 
/// </summary>
public sealed class AsyncRelayCommand:
    ICommand
{
    
    #region Fields
    
    /// <summary>
    /// 
    /// </summary>
    [CanBeNull]
    private readonly Predicate<object?>? _canExecute;
    
    /// <summary>
    /// 
    /// </summary>
    [NotNull]
    private readonly Func<object?, Task> _execute;
    
    #endregion
    
    #region Constructors
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="execute"></param>
    /// <param name="canExecute"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public AsyncRelayCommand(
        Func<object?, Task> execute,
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
    public async void Execute(
        object? parameter)
    {
        await _execute(parameter);
    }
    
    #endregion
    
}