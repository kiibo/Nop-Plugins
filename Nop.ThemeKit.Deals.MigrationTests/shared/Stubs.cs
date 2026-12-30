// Minimal nopCommerce stubs so the REAL migration sources compile standalone.
// They replicate exactly the pieces the migrations rely on:
//  - BaseEntity / NopMigrationAttribute / MigrationProcessType
//  - NameCompatibilityManager.GetTableName (Deal -> TK_Deals_Deal etc., same as the plugin's NameCompatibility)
//  - CreateTableIfNotExists<T> (creates the CURRENT schema table only when missing —
//    which is precisely the nopCommerce behaviour that broke the re-install path)
using System.Globalization;
using FluentMigrator;
using FluentMigrator.Builders.Create.Table;

namespace Nop.Core
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
    }
}

namespace Nop.Data.Migrations
{
    public enum MigrationProcessType
    {
        NoMatter,
        Installation,
        Update
    }

    public partial class NopMigrationAttribute : MigrationAttribute
    {
        public NopMigrationAttribute(string dateTime, string description,
            MigrationProcessType targetMigrationProcess = MigrationProcessType.NoMatter)
            : base(DateTime.ParseExact(dateTime, new[] { "yyyy-MM-dd HH:mm:ss" }, CultureInfo.InvariantCulture).Ticks, description)
        {
            TargetMigrationProcess = targetMigrationProcess;
        }

        public MigrationProcessType TargetMigrationProcess { get; }
    }
}

namespace Nop.Data.Mapping
{
    public static class NameCompatibilityManager
    {
        public static string GetTableName(Type type) => type.Name switch
        {
            "Deal" => "TK_Deals_Deal",
            "DealPriceHistory" => "TK_Deals_PriceHistory",
            "DealClick" => "TK_Deals_Click",
            "DealLocale" => "TK_Deals_DealLocale",
            _ => type.Name
        };
    }
}

namespace Nop.Data.Extensions
{
    public static class MigrationExtensions
    {
        // mimics NopEntityBuilder-based CreateTableIfNotExists<Deal>: no-op when the table exists
        public static void CreateTableIfNotExists<T>(this Migration migration) where T : Nop.Core.BaseEntity, new()
        {
            var tableName = Nop.Data.Mapping.NameCompatibilityManager.GetTableName(typeof(T));
            if (migration.Schema.Table(tableName).Exists())
                return;

            var table = migration.Create.Table(tableName).WithColumn("Id").AsInt32().PrimaryKey().Identity();

            if (typeof(T).Name == "Deal")
            {
                table
                    .WithColumn("Asin").AsString(16).NotNullable()
                    .WithColumn("ProductName").AsString(400).NotNullable()
                    .WithColumn("SeName").AsString(400).NotNullable().WithDefaultValue("")
                    .WithColumn("ImageUrl").AsString(1000).NotNullable().WithDefaultValue("")
                    .WithColumn("Description").AsString(4000).NotNullable()
                    .WithColumn("CategoryId").AsInt32().NotNullable()
                    .WithColumn("AmazonUrl").AsString(1000).NotNullable()
                    .WithColumn("AffiliateUrl").AsString(1000).NotNullable()
                    .WithColumn("DiscountType").AsInt32().NotNullable()
                    .WithColumn("DiscountPercent").AsDecimal(5, 2).NotNullable()
                    .WithColumn("CouponCode").AsString(100).NotNullable()
                    .WithColumn("Source").AsString(100).NotNullable()
                    .WithColumn("Status").AsInt32().NotNullable()
                    .WithColumn("StartDate").AsDateTime().NotNullable()
                    .WithColumn("ExpireDate").AsDateTime().NotNullable()
                    .WithColumn("CreatedOnUtc").AsDateTime().NotNullable();
            }
            else if (typeof(T).Name == "DealPriceHistory")
            {
                table
                    .WithColumn("DealId").AsInt32().NotNullable()
                    .WithColumn("Price").AsDecimal(18, 2).NotNullable()
                    .WithColumn("OriginalPrice").AsDecimal(18, 2).NotNullable()
                    .WithColumn("RecordedOnUtc").AsDateTime().NotNullable()
                    .WithColumn("VerificationSource").AsString(400).NotNullable();
            }
            else if (typeof(T).Name == "DealClick")
            {
                table
                    .WithColumn("DealId").AsInt32().NotNullable()
                    .WithColumn("ClickedOnUtc").AsDateTime().NotNullable()
                    .WithColumn("Referrer").AsString(1000).NotNullable().WithDefaultValue("")
                    .WithColumn("Campaign").AsString(100).NotNullable().WithDefaultValue("");
            }
        }
    }
}
