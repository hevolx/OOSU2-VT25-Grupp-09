using Microsoft.AspNetCore.Components;

namespace WebGUI.Shared
{
    /// <summary>En kolumn i DataGrid. Width null betyder Width="*".</summary>
    public record DataGridColumn<TItem>(string Header, RenderFragment<TItem> Cell, string? Width = null, string? CellClass = null);
}
