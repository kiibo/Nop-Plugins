using Microsoft.AspNetCore.Mvc.Rendering;

namespace Nop.Plugin.ThemeKit.Deals.Models;

/// <summary>Admin "Import deals from another site" page.</summary>
public class ImportModel
{
    public string? SourceUrl { get; set; }
    public string? Token { get; set; }

    public bool Publish { get; set; } = true;
    public bool UpdateExisting { get; set; } = true;
}

/// <summary>Checkbox row of the fetched remote deals.</summary>
public class RemoteDealRowModel
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal OriginalPrice { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string ExpireDate { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public bool AlreadyImported { get; set; }
}

/// <summary>Payload of the import-selected request.</summary>
public class ImportSelectedRequest
{
    public string? SourceSite { get; set; }
    public bool Publish { get; set; } = true;
    public bool UpdateExisting { get; set; } = true;
    public IList<DealExportItemModel> Deals { get; set; } = new List<DealExportItemModel>();
}
