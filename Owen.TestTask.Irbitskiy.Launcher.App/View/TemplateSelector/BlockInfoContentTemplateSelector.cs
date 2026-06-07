using System.Windows;
using System.Windows.Controls;

using Owen.TestTask.Irbitskiy.Launcher.App.Data;
using Owen.TestTask.Irbitskiy.Launcher.App.ViewModel;

namespace Owen.TestTask.Irbitskiy.Launcher.App.View.TemplateSelector;

/// <summary>
/// 
/// </summary>
public sealed class BlockInfoContentTemplateSelector:
    DataTemplateSelector
{

    #region System.Windows.Controls.DataTemplateSelector overrides

    /// <inheritdoc cref="DataTemplateSelector.SelectTemplate" />
    public override DataTemplate? SelectTemplate(
        object item,
        DependencyObject container)
    {
        if (container is not FrameworkElement frameworkElement)
        {
            throw new ArgumentException("Invalid container type.", nameof(container));
        }

        var blockType = item switch
        {
            BlockType type => type,
            BlockInfoViewModel blockInfo => blockInfo.Type,
            _ => throw new ArgumentException("Invalid item type.", nameof(item))
        };

        var resourceKey = blockType switch
        {
            BlockType.Circle => "CircleContentTemplate",
            BlockType.Square => "SquareContentTemplate",
            BlockType.Rhombus => "RhombusContentTemplate",
            _ => throw new ArgumentException("Invalid block type.", nameof(item))
        };

        return frameworkElement.FindResource(resourceKey) as DataTemplate;
    }

    #endregion

}
