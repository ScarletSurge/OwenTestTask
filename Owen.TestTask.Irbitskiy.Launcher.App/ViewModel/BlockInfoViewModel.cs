using Owen.TestTask.Irbitskiy.Launcher.App.Data;
using Owen.TestTask.Irbitskiy.WPF.MVVM.Command;
using Owen.TestTask.Irbitskiy.WPF.MVVM.Core;
using System.Text.Json.Serialization;
using System.Windows.Input;

namespace Owen.TestTask.Irbitskiy.Launcher.App.ViewModel;

/// <summary>
/// 
/// </summary>
public sealed class BlockInfoViewModel:
    ViewModelBase
{

    #region Fields

    /// <summary>
    /// Block unique identifier.
    /// </summary>
    private Guid _id;

    /// <summary>
    /// Block name.
    /// </summary>
    private string _name;

    /// <summary>
    /// Block type (circle, square, rhombus).
    /// </summary>
    private BlockType _type;
    
    /// <summary>
    /// Block UI X coord.
    /// </summary>
    private double _x;
    
    /// <summary>
    /// Block UI Y coord.
    /// </summary>
    private double _y;
    
    /// <summary>
    /// Block state (active, disabled).
    /// </summary>
    private BlockState _state;

    #region Command

    /// <summary>
    /// 
    /// </summary>
    [JsonIgnore]
    private readonly Lazy<ICommand> _selectionRequestedCommand;

    #endregion

    #region Event

    /// <summary>
    /// 
    /// </summary>
    public event Action<BlockInfoViewModel> SelectionRequested;

    #endregion

    #endregion

    #region Constructors

    /// <summary>
    /// 
    /// </summary>
    public BlockInfoViewModel(
        string name,
        BlockType type,
        double x,
        double y)
    {
        _id = Guid.NewGuid();
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Type = type;
        X = x;
        Y = y;
        State = BlockState.Active; // default value by task prerequisites

        _selectionRequestedCommand = new Lazy<ICommand>(() => new RelayCommand(SelectionRequestedCommandAction));
    }

    #endregion

    #region Properties

    /// <summary>
    /// Block unique identifier.
    /// </summary>
    public Guid Id
    {
        get =>
            _id;

        set =>
            SetProperty(ref _id, value);
    }

    /// <summary>
    /// Block name.
    /// </summary>
    public string Name
    {
        get =>
            _name;

        set =>
            SetProperty(ref _name, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public BlockType Type
    {
        get =>
            _type;

        set =>
            SetProperty(ref _type, value);
    }

    /// <summary>
    /// Block UI X coord.
    /// </summary>
    public double X
    {
        get =>
            _x;

        set =>
            SetProperty(ref _x, value);
    }

    /// <summary>
    /// Block UI Y coord.
    /// </summary>
    public double Y
    {
        get =>
            _y;

        set =>
            SetProperty(ref _y, value);
    }

    /// <summary>
    /// Block UI state.
    /// </summary>
    public BlockState State
    {
        get =>
            _state;

        set =>
            SetProperty(ref _state, value);
    }

    #region Command

    /// <summary>
    /// 
    /// </summary>
    [JsonIgnore]
    public ICommand SelectionRequestedCommand =>
        _selectionRequestedCommand.Value;

    #endregion

    #endregion

    #region Methods

    #region Command

    /// <summary>
    /// 
    /// </summary>
    /// <param name="notUsed"></param>
    private void SelectionRequestedCommandAction(
        object? notUsed)
    {
        SelectionRequested?.Invoke(this);
    }

    #endregion

    #endregion

}
