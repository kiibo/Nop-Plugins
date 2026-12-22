namespace Nop.Plugin.ThemeKit.Deals.Models;

/// <summary>"Deal Publisher" page: generated English deal pages with their SEO metadata.</summary>
public class PublisherModel
{
    public IList<PublisherItemModel> Items { get; set; } = new List<PublisherItemModel>();

    public int CategoryId { get; set; }
    public int StatusId { get; set; }

    public IList<PublisherCategoryModel> Categories { get; set; } = new List<PublisherCategoryModel>();

    public int PublishedCount { get; set; }
    public int UnpublishedCount { get; set; }
}

public class PublisherCategoryModel
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DealCount { get; set; }
}

/// <summary>One generated page row: link + auto-generated SEO metadata.</summary>
public class PublisherItemModel
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string DiscountLabel { get; set; } = string.Empty;

    /// <summary>Store-relative URL of the generated page.</summary>
    public string PageUrl { get; set; } = string.Empty;

    public bool IsPublished { get; set; }
    public int Status { get; set; }
    public string StatusLabel { get; set; } = string.Empty;
    public DateTime ExpireDate { get; set; }

    //auto-generated English SEO metadata
    public string MetaTitle { get; set; } = string.Empty;
    public string MetaDescription { get; set; } = string.Empty;
    public string MetaKeywords { get; set; } = string.Empty;
}

/// <summary>SEO metadata generated for one deal page.</summary>
public class DealSeoModel
{
    public string MetaTitle { get; set; } = string.Empty;
    public string MetaDescription { get; set; } = string.Empty;
    public string MetaKeywords { get; set; } = string.Empty;
    public string Heading { get; set; } = string.Empty;
    public string SubHeading { get; set; } = string.Empty;
}
