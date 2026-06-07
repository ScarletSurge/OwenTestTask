using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using Owen.TestTask.Irbitskiy.WPF.MVVM.Core;

namespace Owen.TestTask.Irbitskiy.Launcher.App.ViewModel;

/// <summary>
/// 
/// </summary>
public sealed class ProjectViewModel:
    ViewModelBase
{

    #region Fields

    /// <summary>
    /// Project id.
    /// </summary>
    private readonly Guid _id;

    /// <summary>
    /// 
    /// </summary>
    private ObservableCollection<BlockInfoViewModel> _blocks;

    /// <summary>
    /// 
    /// </summary>
    private BlockInfoViewModel? _selectedBlockInfo;

    #endregion

    #region Constructors

    /// <summary>
    /// 
    /// </summary>
    public ProjectViewModel()
    {
        ProjectId = Guid.NewGuid();
        Blocks = new ObservableCollection<BlockInfoViewModel>();
        SelectedBlockInfo = null;
    }

    #endregion

    #region Properties

    /// <summary>
    /// 
    /// </summary>
    public Guid ProjectId
    {
        get =>
            _id;

        init =>
            _id = value;
    }

    /// <summary>
    /// 
    /// </summary>
    public ObservableCollection<BlockInfoViewModel> Blocks
    {
        get =>
            _blocks;

        set =>
            _blocks = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// 
    /// </summary>
    [JsonIgnore]
    public BlockInfoViewModel? SelectedBlockInfo
    {
        get =>
            _selectedBlockInfo;

        set =>
            SetProperty(ref _selectedBlockInfo, value);
    }

    /// <summary>
    /// For JSON deserialization purpose only!
    /// </summary>
    public Guid? SelectedBlockInfoId
    {
        get;

        set;
    }

    #endregion

}