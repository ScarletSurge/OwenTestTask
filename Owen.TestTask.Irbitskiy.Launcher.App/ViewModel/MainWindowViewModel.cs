using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;

using Owen.TestTask.Irbitskiy.WPF.MVVM.Command;
using Owen.TestTask.Irbitskiy.WPF.MVVM.Core;

namespace Owen.TestTask.Irbitskiy.Launcher.App.ViewModel;

/// <summary>
/// 
/// </summary>
public sealed class MainWindowViewModel:
    ViewModelBase
{

    #region Constants

    /// <summary>
    /// Doubles comparison epsilon.
    /// </summary>
    private const double EPSILON = 1e-9;

    #endregion

    #region Fields

    /// <summary>
    /// This is bad, I know :( But it is needed to pass parameter to [Open/Save]FileDialog.ShowDialog method...
    /// </summary>
    private readonly Window _viewContext;

    /// <summary>
    /// 
    /// </summary>
    private ProjectViewModel _project;

    /// <summary>
    /// 
    /// </summary>
    private bool _blockInfoInputDialogVisible;

    /// <summary>
    /// 
    /// </summary>
    private string _blockInfoInputDialogErrorMessage;

    /// <summary>
    /// 
    /// </summary>
    private bool _messageDialogVisible;

    /// <summary>
    /// 
    /// </summary>
    private string _messageDialogMessage;

    /// <summary>
    /// 
    /// </summary>
    private bool _unsavedChangesWarningDialogVisible;

    /// <summary>
    /// 
    /// </summary>
    private bool _anyChangesWasMade;

    /// <summary>
    /// 
    /// </summary>
    private Action? _unsavedChangesWarningDialogYesCallback;

    /// <summary>
    /// 
    /// </summary>
    private Func<Task>? _unsavedChangesWarningDialogYesCallbackAsync;

    /// <summary>
    /// 
    /// </summary>
    private BlockInfoViewModel _blockInfoToInput;

    #region Command

    /// <summary>
    /// 
    /// </summary>
    private readonly Lazy<ICommand> _createNewProjectCommand;

    /// <summary>
    /// 
    /// </summary>
    private readonly Lazy<ICommand> _openProjectCommand;

    /// <summary>
    /// 
    /// </summary>
    private readonly Lazy<ICommand> _saveProjectCommand;

    /// <summary>
    /// 
    /// </summary>
    private readonly Lazy<ICommand> _exitCommand;

    /// <summary>
    /// 
    /// </summary>
    private readonly Lazy<ICommand> _aboutCommand;

    /// <summary>
    /// 
    /// </summary>
    private readonly Lazy<ICommand> _addNewBlockCommand;

    /// <summary>
    /// 
    /// </summary>
    private readonly Lazy<ICommand> _removeSelectedBlockCommand;

    /// <summary>
    /// 
    /// </summary>
    private readonly Lazy<ICommand> _blockInfoToInputAcceptCommand;

    /// <summary>
    /// 
    /// </summary>
    private readonly Lazy<ICommand> _blockInfoToInputCancelCommand;

    /// <summary>
    /// 
    /// </summary>
    private readonly Lazy<ICommand> _messageDialogOKCommand;

    /// <summary>
    /// 
    /// </summary>
    private readonly Lazy<ICommand> _unsavedChangesWarningDialogYesCommand;

    /// <summary>
    /// 
    /// </summary>
    private readonly Lazy<ICommand> _unsavedChangesWarningDialogNoCommand;

    #endregion

    #endregion

    #region Constructors

    /// <summary>
    /// 
    /// </summary>
    public MainWindowViewModel(
        Window viewContext)
    {
        _viewContext = viewContext ?? throw new ArgumentNullException(nameof(viewContext));
        Project = new ProjectViewModel();
        RefreshBlockInfoToInput();
        BlockInfoInputDialogErrorMessage = string.Empty;
        _anyChangesWasMade = false;

        _createNewProjectCommand = new Lazy<ICommand>(() => new RelayCommand(CreateNewProjectCommandAction));
        _openProjectCommand = new Lazy<ICommand>(() => new AsyncRelayCommand(OpenProjectCommandActionAsync));
        _saveProjectCommand = new Lazy<ICommand>(() => new AsyncRelayCommand(SaveProjectCommandActionAsync));
        _exitCommand = new Lazy<ICommand>(() => new RelayCommand(ExitCommandAction));
        _aboutCommand = new Lazy<ICommand>(() => new RelayCommand(AboutCommandAction));
        _addNewBlockCommand = new Lazy<ICommand>(() => new RelayCommand(AddNewBlockCommandAction));
        _removeSelectedBlockCommand = new Lazy<ICommand>(() => new RelayCommand(RemoveSelectedBlockCommandAction, RemoveSelectedBlockCommandActionCanExecute));
        _blockInfoToInputAcceptCommand = new Lazy<ICommand>(() => new RelayCommand(BlockInfoToInputAcceptCommandAction, BlockInfoToInputAcceptCommandActionCanExecute));
        _blockInfoToInputCancelCommand = new Lazy<ICommand>(() => new RelayCommand(BlockInfoToInputCancelCommandAction));
        _messageDialogOKCommand = new Lazy<ICommand>(() => new RelayCommand(MessageDialogOkCommandAction));
        _unsavedChangesWarningDialogYesCommand = new Lazy<ICommand>(() => new AsyncRelayCommand(UnsavedChangesWarningDialogYesCommandActionAsync));
        _unsavedChangesWarningDialogNoCommand = new Lazy<ICommand>(() => new RelayCommand(UnsavedChangesWarningDialogNoCommandAction));
    }

    #endregion

    #region Properties

    /// <summary>
    /// 
    /// </summary>
    public ProjectViewModel Project
    {
        get =>
            _project;

        private set =>
            SetProperty(ref _project, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public bool BlockInfoInputDialogVisible
    {
        get =>
            _blockInfoInputDialogVisible;

        private set =>
            SetProperty(ref _blockInfoInputDialogVisible, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public string BlockInfoInputDialogErrorMessage
    {
        get =>
            _blockInfoInputDialogErrorMessage;

        private set =>
            SetProperty(ref _blockInfoInputDialogErrorMessage, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public bool MessageDialogVisible
    {
        get =>
            _messageDialogVisible;

        private set =>
            SetProperty(ref _messageDialogVisible, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public BlockInfoViewModel BlockInfoToInput
    {
        get =>
            _blockInfoToInput;

        private set =>
            SetProperty(ref _blockInfoToInput, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public string MessageDialogMessage
    {
        get =>
            _messageDialogMessage;

        private set =>
            SetProperty(ref _messageDialogMessage, value);
    }

    /// <summary>
    /// 
    /// </summary>
    public bool UnsavedChangesWarningDialogVisible
    {
        get =>
            _unsavedChangesWarningDialogVisible;

        private set =>
            SetProperty(ref _unsavedChangesWarningDialogVisible, value);
    }

    #region Command

    /// <summary>
    /// 
    /// </summary>
    public ICommand CreateNewProjectCommand =>
        _createNewProjectCommand.Value;

    /// <summary>
    /// 
    /// </summary>
    public ICommand OpenProjectCommand =>
        _openProjectCommand.Value;

    /// <summary>
    /// 
    /// </summary>
    public ICommand SaveProjectCommand =>
        _saveProjectCommand.Value;

    /// <summary>
    /// 
    /// </summary>
    public ICommand ExitCommand =>
        _exitCommand.Value;

    /// <summary>
    /// 
    /// </summary>
    public ICommand AboutCommand =>
        _aboutCommand.Value;

    /// <summary>
    /// 
    /// </summary>
    public ICommand AddNewBlockCommand =>
        _addNewBlockCommand.Value;

    /// <summary>
    /// 
    /// </summary>
    public ICommand RemoveSelectedBlockCommand =>
        _removeSelectedBlockCommand.Value;

    /// <summary>
    /// 
    /// </summary>
    public ICommand BlockInfoToInputAcceptCommand =>
        _blockInfoToInputAcceptCommand.Value;

    /// <summary>
    /// 
    /// </summary>
    public ICommand BlockInfoToInputCancelCommand =>
        _blockInfoToInputCancelCommand.Value;

    /// <summary>
    /// 
    /// </summary>
    public ICommand MessageDialogOKCommand =>
        _messageDialogOKCommand.Value;

    /// <summary>
    /// 
    /// </summary>
    public ICommand UnsavedChangesWarningDialogYesCommand =>
        _unsavedChangesWarningDialogYesCommand.Value;

    /// <summary>
    /// 
    /// </summary>
    public ICommand UnsavedChangesWarningDialogNoCommand =>
        _unsavedChangesWarningDialogNoCommand.Value;

    #endregion

    #endregion

    #region Methods

    /// <summary>
    /// 
    /// </summary>
    private void RefreshBlockInfoToInput()
    {
        BlockInfoToInput = new BlockInfoViewModel(string.Empty, Data.BlockType.Circle, 0.0, 0.0);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="toSelect"></param>
    private void BlockInfoSelectionRequested(
        BlockInfoViewModel toSelect)
    {
        Project.SelectedBlockInfo = ReferenceEquals(Project.SelectedBlockInfo, toSelect)
            ? null
            : toSelect;
        _anyChangesWasMade = true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="message"></param>
    private void ShowMessage(
        string message)
    {
        MessageDialogMessage = message;
        MessageDialogVisible = true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="yesCallback"></param>
    private void ShowUnsavedChangesWarning(
        Action yesCallback)
    {
        if (!_anyChangesWasMade)
        {
            return;
        }

        _unsavedChangesWarningDialogYesCallback = yesCallback;
        _unsavedChangesWarningDialogYesCallbackAsync = null;

        UnsavedChangesWarningDialogVisible = true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="yesCallback"></param>
    private void ShowUnsavedChangesWarning(
        Func<Task> yesCallback)
    {
        if (!_anyChangesWasMade)
        {
            return;
        }

        _unsavedChangesWarningDialogYesCallback = null;
        _unsavedChangesWarningDialogYesCallbackAsync = yesCallback;

        UnsavedChangesWarningDialogVisible = true;
    }

    #region Command

    /// <summary>
    /// 
    /// </summary>
    /// <param name="notUsed"></param>
    private void CreateNewProjectCommandAction(
        object? notUsed)
    {
        if (!_anyChangesWasMade)
        {
            Project.SelectedBlockInfo = null;
            Project = new ProjectViewModel();
            RefreshBlockInfoToInput();
            return;
        }

        ShowUnsavedChangesWarning(() =>
        {
            Project.SelectedBlockInfo = null;
            Project = new ProjectViewModel();
            RefreshBlockInfoToInput();
        });
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="notUsed"></param>
    /// <returns></returns>
    private Task OpenProjectCommandActionAsync(
        object? notUsed)
    {
        if (!_anyChangesWasMade)
        {
            return OpenProjectCommandActionAsync();
        }

        ShowUnsavedChangesWarning(OpenProjectCommandActionAsync);

        return Task.CompletedTask;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private async Task OpenProjectCommandActionAsync()
    {
        var openFileDialog = new OpenFileDialog
        {
            InitialDirectory = AppDomain.CurrentDomain.BaseDirectory,
            Multiselect = false,
            CheckFileExists = true,
            Title = "Select project file to open...",
            Filter = "Java Script Object Notation File (*.json)|*.json"
        };
        if (openFileDialog.ShowDialog(_viewContext) != true)
        {
            return;
        }

        await using var jsonFileStream = new FileStream(openFileDialog.FileName, FileMode.Open);

        ProjectViewModel? readProjectViewModel = null;
        try
        {
            readProjectViewModel = await JsonSerializer.DeserializeAsync<ProjectViewModel>(jsonFileStream, new JsonSerializerOptions
            {
                IndentCharacter = ' ',
                WriteIndented = true
            });

            if (readProjectViewModel is null)
            {
                ShowMessage("Failed to load project!");
                return;
            }
        }
        catch (JsonException ex)
        {
            ShowMessage($"Can't open project file: there is an format error in JSON file at line {ex.LineNumber}, position {ex.BytePositionInLine}.");
            return;
        }

        foreach (var oldProjectBlock in Project.Blocks)
        {
            oldProjectBlock.SelectionRequested -= BlockInfoSelectionRequested;
        }
        foreach (var newProjectBlock in readProjectViewModel.Blocks)
        {
            newProjectBlock.SelectionRequested += BlockInfoSelectionRequested;
        }
        readProjectViewModel.SelectedBlockInfo = readProjectViewModel.Blocks.SingleOrDefault(b => b.Id.Equals(readProjectViewModel.SelectedBlockInfoId));
        
        Project = readProjectViewModel;

        ShowMessage("Project opened successfully.");
        _anyChangesWasMade = false;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="notUsed"></param>
    /// <returns></returns>
    private async Task SaveProjectCommandActionAsync(
        object? notUsed)
    {
        var saveFileDialog = new SaveFileDialog
        {
            InitialDirectory = AppDomain.CurrentDomain.BaseDirectory,
            CheckFileExists = false,
            OverwritePrompt = true,
            Title = "Saving project file...",
            Filter = "Java Script Object Notation File (*.json)|*.json"
        };
        if (saveFileDialog.ShowDialog(_viewContext) != true)
        {
            return;
        }

        Project.SelectedBlockInfoId = Project.SelectedBlockInfo?.Id;

        await using var jsonFileStream = new FileStream(saveFileDialog.FileName, FileMode.Create);

        await JsonSerializer.SerializeAsync(jsonFileStream, Project, new JsonSerializerOptions
        {
            IndentCharacter = ' ',
            WriteIndented = true
        });

        ShowMessage("Project saved successfully.");
        _anyChangesWasMade = false;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="notUsed"></param>
    private void ExitCommandAction(
        object? notUsed)
    {
        ShowUnsavedChangesWarning(() =>
        {
            Application.Current.Shutdown(0);
        });
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="notUsed"></param>
    private void AboutCommandAction(
        object? notUsed)
    {
        ShowMessage("Made by Irbitskiy Ilya Sergeevich.");
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="notUsed"></param>
    private void AddNewBlockCommandAction(
        object? notUsed)
    {
        BlockInfoInputDialogVisible = true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="notUsed"></param>
    private void RemoveSelectedBlockCommandAction(
        object? notUsed)
    {
        if (Project.SelectedBlockInfo is null)
        {
            return;
        }

        Project.Blocks.Remove(Project.SelectedBlockInfo);
        Project.SelectedBlockInfo.SelectionRequested -= BlockInfoSelectionRequested;
        Project.SelectedBlockInfo = null;

        _anyChangesWasMade = true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="notUsed"></param>
    /// <returns></returns>
    private bool RemoveSelectedBlockCommandActionCanExecute(
        object? notUsed)
    {
        return Project.SelectedBlockInfo != null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="notUsed"></param>
    private void BlockInfoToInputAcceptCommandAction(
        object? notUsed)
    {
        BlockInfoInputDialogVisible = false;
        BlockInfoToInput.SelectionRequested += BlockInfoSelectionRequested;
        Project.Blocks.Add(BlockInfoToInput);
        RefreshBlockInfoToInput();

        _anyChangesWasMade = true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="notUsed"></param>
    /// <returns></returns>
    private bool BlockInfoToInputAcceptCommandActionCanExecute(
        object? notUsed)
    {
        var errorMessageBuilder = new StringBuilder();
        if (BlockInfoToInput.X <= -EPSILON)
        {
            errorMessageBuilder.AppendLine("X coordinate can't be negative.");
        }
        if (BlockInfoToInput.Y <= -EPSILON)
        {
            errorMessageBuilder.AppendLine("Y coordinate can't be negative.");
        }
        if (string.IsNullOrEmpty(BlockInfoToInput.Name))
        {
            errorMessageBuilder.AppendLine("Name can't be empty.");
        }
        if (Project.Blocks.Any(pb => pb.Name.Equals(BlockInfoToInput.Name)))
        {
            errorMessageBuilder.AppendLine("Block with such name already exists.");
        }

        if (errorMessageBuilder.Length == 0)
        {
            BlockInfoInputDialogErrorMessage = string.Empty;
            return true;
        }

        errorMessageBuilder.Remove(errorMessageBuilder.Length - 1, 1);
        BlockInfoInputDialogErrorMessage = errorMessageBuilder.ToString();

        return false;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="notUsed"></param>
    private void BlockInfoToInputCancelCommandAction(
        object? notUsed)
    {
        BlockInfoInputDialogVisible = false;
        RefreshBlockInfoToInput();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="notUsed"></param>
    private void MessageDialogOkCommandAction(
        object? notUsed)
    {
        MessageDialogVisible = false;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="notUsed"></param>
    private async Task UnsavedChangesWarningDialogYesCommandActionAsync(
        object? notUsed)
    {
        UnsavedChangesWarningDialogVisible = false;

        _unsavedChangesWarningDialogYesCallback?.Invoke();
        await (_unsavedChangesWarningDialogYesCallbackAsync?.Invoke() ?? Task.CompletedTask);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="notUsed"></param>
    private void UnsavedChangesWarningDialogNoCommandAction(
        object? notUsed)
    {
        UnsavedChangesWarningDialogVisible = false;
    }

    #endregion

    #endregion

}