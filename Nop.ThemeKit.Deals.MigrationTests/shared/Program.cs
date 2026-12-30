// Integration test for the ThemeKit.Deals migrations against a real database (SQLite)
// using the same FluentMigrator version as nopCommerce 5.00 (8.0.1).
//
// Scenarios (mirroring how nopCommerce invokes plugin migrations):
//   S1 fresh install        : SchemaMigration.Up (Installation) + SeNameMigration.Up + ImageUrlMigration.Up (NoMatter on install) + rerun (idempotency)
//   S2 re-install, OLD table: uninstall keeps data tables -> TK_Deals_Deal exists WITHOUT SeName
//                             -> SchemaMigration.Up + SeNameMigration.Up + ImageUrlMigration.Up + rerun
//                             (this is the reported crash: "Key column 'SeName' doesn't exist")
//   S3 update-only, OLD table: SeNameMigration.Up + ImageUrlMigration.Up (the update-plugins path)
//
// Exit code 0 = all assertions passed.
using FluentMigrator;
using FluentMigrator.Runner;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Nop.Plugin.ThemeKit.Deals.Data.Migrations;

var mode = args.Length > 0 ? args[0] : "all"; // "old" = expect S2 to crash (bug reproduction), "new" = expect all pass
var failures = 0;

void Check(bool ok, string what)
{
    Console.WriteLine((ok ? "  PASS " : "  FAIL ") + what);
    if (!ok) failures++;
}

void Exec(string db, string sql)
{
    using var conn = new SqliteConnection($"Data Source={db}");
    conn.Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = sql;
    cmd.ExecuteNonQuery();
}

List<string> Columns(string db, string table)
{
    var result = new List<string>();
    using var conn = new SqliteConnection($"Data Source={db}");
    conn.Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = $"PRAGMA table_info({table})";
    using var r = cmd.ExecuteReader();
    while (r.Read()) result.Add(r.GetString(1));
    return result;
}

bool TableExists(string db, string table)
{
    using var conn = new SqliteConnection($"Data Source={db}");
    conn.Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{table}'";
    return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
}

List<string> Indexes(string db, string table)
{
    var result = new List<string>();
    using var conn = new SqliteConnection($"Data Source={db}");
    conn.Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = $"PRAGMA index_list({table})";
    using var r = cmd.ExecuteReader();
    while (r.Read()) result.Add(r.GetString(1));
    return result;
}

// SQLite quirk: CREATE INDEX with quoted identifiers silently succeeds even when the column
// does not exist (MySQL raises "Key column 'X' doesn't exist"). A "dangling" index whose
// column is missing from the table is therefore how the original bug manifests on SQLite.
List<string> DanglingIndexes(string db, string table)
{
    var cols = Columns(db, table);
    var result = new List<string>();
    foreach (var idx in Indexes(db, table).Where(i => !i.StartsWith("sqlite_")))
    {
        using var conn = new SqliteConnection($"Data Source={db}");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"PRAGMA index_info(\"{idx}\")";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            // a dangling index reports cid < 0 / NULL column name (verified: cid=-2, name=NULL)
            var cid = r.IsDBNull(1) ? -1 : r.GetInt32(1);
            var name = r.IsDBNull(2) ? null : r.GetString(2);
            if (cid < 0 || name == null || !cols.Contains(name))
            {
                result.Add(idx);
                break;
            }
        }
    }
    return result;
}

IMigrationRunner BuildRunner(string db)
{
    var services = new ServiceCollection()
        .AddFluentMigratorCore()
        .ConfigureRunner(rb => rb
            .AddSQLite()
            .WithGlobalConnectionString($"Data Source={db}")
            .ScanIn(typeof(SchemaMigration).Assembly).For.Migrations())
        .AddLogging(lb => lb.AddFluentMigratorConsole())
        .BuildServiceProvider();
    var scope = services.CreateScope();
    return scope.ServiceProvider.GetRequiredService<IMigrationRunner>();
}

string NewDb(string name)
{
    var path = Path.Combine(Path.GetTempPath(), $"migtest-{name}-{Guid.NewGuid():N}.db");
    SqliteConnection.ClearAllPools();
    if (File.Exists(path)) File.Delete(path);
    return path;
}

void CreateOldSchema(string db, bool withImageUrl)
{
    // TK_Deals_Deal as created by plugin 5.00.2/5.00.4 (no SeName) or 5.00.1 (no SeName, no ImageUrl)
    var imageCol = withImageUrl ? "ImageUrl NVARCHAR(1000) NOT NULL DEFAULT ''," : "";
    Exec(db, $@"CREATE TABLE TK_Deals_Deal (
        Id INTEGER PRIMARY KEY AUTOINCREMENT, Asin NVARCHAR(16) NOT NULL, ProductName NVARCHAR(400) NOT NULL,
        {imageCol}
        Description NVARCHAR(4000) NOT NULL, CategoryId INT NOT NULL, AmazonUrl NVARCHAR(1000) NOT NULL,
        AffiliateUrl NVARCHAR(1000) NOT NULL, DiscountType INT NOT NULL, DiscountPercent DECIMAL(5,2) NOT NULL,
        CouponCode NVARCHAR(100) NOT NULL, Source NVARCHAR(100) NOT NULL, Status INT NOT NULL,
        StartDate DATETIME NOT NULL, ExpireDate DATETIME NOT NULL, CreatedOnUtc DATETIME NOT NULL)");
    Exec(db, "CREATE INDEX IX_TK_Deals_Deal_Asin ON TK_Deals_Deal (Asin)");
    Exec(db, "CREATE INDEX IX_TK_Deals_Deal_Status_ExpireDate ON TK_Deals_Deal (Status, ExpireDate)");
    Exec(db, "CREATE INDEX IX_TK_Deals_Deal_CategoryId ON TK_Deals_Deal (CategoryId)");
    Exec(db, @"CREATE TABLE TK_Deals_PriceHistory (Id INTEGER PRIMARY KEY AUTOINCREMENT, DealId INT NOT NULL,
        Price DECIMAL(18,2) NOT NULL, OriginalPrice DECIMAL(18,2) NOT NULL, RecordedOnUtc DATETIME NOT NULL,
        VerificationSource NVARCHAR(400) NOT NULL)");
    Exec(db, "CREATE INDEX IX_TK_Deals_PriceHistory_DealId ON TK_Deals_PriceHistory (DealId)");
    Exec(db, @"CREATE TABLE TK_Deals_Click (Id INTEGER PRIMARY KEY AUTOINCREMENT, DealId INT NOT NULL,
        ClickedOnUtc DATETIME NOT NULL, Referrer NVARCHAR(1000) NOT NULL DEFAULT '', Campaign NVARCHAR(100) NOT NULL DEFAULT '')");
    Exec(db, "CREATE INDEX IX_TK_Deals_Click_DealId ON TK_Deals_Click (DealId, ClickedOnUtc)");
}

void AssertFullSchema(string db, string label)
{
    var cols = Columns(db, "TK_Deals_Deal");
    Check(cols.Contains("SeName"), $"{label}: SeName column present");
    Check(cols.Contains("ImageUrl"), $"{label}: ImageUrl column present");
    Check(cols.Contains("Price"), $"{label}: Price column present");
    Check(cols.Contains("OriginalPrice"), $"{label}: OriginalPrice column present");
    Check(cols.Contains("CategoryName"), $"{label}: CategoryName column present");
    Check(cols.Contains("BuyButtonText"), $"{label}: BuyButtonText column present");
    Check(TableExists(db, "TK_Deals_DealLocale"), $"{label}: DealLocale table present");
    Check(cols.Contains("SourceSite"), $"{label}: SourceSite column present");
    Check(cols.Contains("SourceDealId"), $"{label}: SourceDealId column present");
    var idx = Indexes(db, "TK_Deals_Deal");
    Check(idx.Contains("IX_TK_Deals_Deal_SeName"), $"{label}: SeName index present");
    Check(idx.Contains("IX_TK_Deals_Deal_Asin"), $"{label}: Asin index present");
    var dangling = DanglingIndexes(db, "TK_Deals_Deal");
    Check(dangling.Count == 0, $"{label}: no dangling indexes (every indexed column exists)");
}

// ---------- S1: fresh install ----------
{
    Console.WriteLine("S1 fresh install");
    var db = NewDb("s1");
    var runner = BuildRunner(db);
    runner.Up(new SchemaMigration());
    runner.Up(new ImageUrlMigration());
    runner.Up(new SeNameMigration());
    runner.Up(new DealFieldsMigration());
    runner.Up(new DealLocaleMigration());
    runner.Up(new UrlConsolidationMigration());
    runner.Up(new SyncFieldsMigration());
    AssertFullSchema(db, "S1 first run");
    try
    {
        runner.Up(new SchemaMigration());
        runner.Up(new ImageUrlMigration());
        runner.Up(new SeNameMigration());
        runner.Up(new DealFieldsMigration());
        runner.Up(new DealLocaleMigration());
        runner.Up(new UrlConsolidationMigration());
        runner.Up(new SyncFieldsMigration());
        AssertFullSchema(db, "S1 rerun (idempotent)");
    }
    catch (Exception ex) { Check(false, $"S1 rerun threw: {ex.Message}"); }
}

// ---------- S2: re-install over old tables (the reported crash) ----------
{
    Console.WriteLine("S2 re-install over old tables (uninstall keeps data tables)");
    var db = NewDb("s2");
    CreateOldSchema(db, withImageUrl: true); // exactly the breezescout state: 5.00.x table without SeName
    var runner = BuildRunner(db);
    try
    {
        runner.Up(new SchemaMigration());   // Installation migration
        var danglingAfterSchema = DanglingIndexes(db, "TK_Deals_Deal");
        if (mode == "old")
        {
            // the original defect: the installation migration created an index on the
            // missing SeName column (MySQL crashes here; SQLite leaves a dangling index)
            Check(danglingAfterSchema.Contains("IX_TK_Deals_Deal_SeName"),
                "S2 REPRODUCED original bug: SchemaMigration created a dangling SeName index on the old table");
            Console.WriteLine("  (on MySQL this exact statement raises: Key column 'SeName' doesn't exist in table)");
        }
        else
        {
            Check(danglingAfterSchema.Count == 0, "S2 after SchemaMigration: no dangling index (SeName index skipped while the column is missing)");
            runner.Up(new ImageUrlMigration()); // NoMatter migrations run on install too
            runner.Up(new SeNameMigration());
            runner.Up(new DealFieldsMigration());
            runner.Up(new DealLocaleMigration());
            runner.Up(new UrlConsolidationMigration());
            runner.Up(new SyncFieldsMigration());
            AssertFullSchema(db, "S2 install over old tables");
            try
            {
                runner.Up(new SchemaMigration());
                runner.Up(new ImageUrlMigration());
                runner.Up(new SeNameMigration());
                runner.Up(new DealFieldsMigration());
                runner.Up(new DealLocaleMigration());
                AssertFullSchema(db, "S2 rerun (idempotent)");
            }
            catch (Exception ex) { Check(false, $"S2 rerun threw: {ex.Message}"); }
        }
    }
    catch (Exception ex)
    {
        if (mode == "old" && ex.Message.Contains("SeName"))
            Console.WriteLine($"  REPRODUCED original bug (crash): {ex.Message}");
        else
            Check(false, $"S2 threw unexpectedly: {ex.GetType().Name}: {ex.Message}");
    }
}

// ---------- S2b: re-install over a 5.00.1 table (no ImageUrl, no SeName) ----------
if (mode != "old")
{
    Console.WriteLine("S2b re-install over 5.00.1 tables (no ImageUrl, no SeName)");
    var db = NewDb("s2b");
    CreateOldSchema(db, withImageUrl: false);
    var runner = BuildRunner(db);
    try
    {
        runner.Up(new SchemaMigration());
        runner.Up(new ImageUrlMigration());
        runner.Up(new SeNameMigration());
        runner.Up(new DealFieldsMigration());
        runner.Up(new DealLocaleMigration());
        runner.Up(new UrlConsolidationMigration());
        runner.Up(new SyncFieldsMigration());
        AssertFullSchema(db, "S2b install over 5.00.1 tables");
    }
    catch (Exception ex) { Check(false, $"S2b threw: {ex.Message}"); }
}

// ---------- S3: update-only path over old tables ----------
{
    Console.WriteLine("S3 update path over old tables");
    var db = NewDb("s3");
    CreateOldSchema(db, withImageUrl: true);
    var runner = BuildRunner(db);
    try
    {
        runner.Up(new ImageUrlMigration());
        runner.Up(new SeNameMigration());
        runner.Up(new DealFieldsMigration());
        runner.Up(new DealLocaleMigration());
        runner.Up(new UrlConsolidationMigration());
        runner.Up(new SyncFieldsMigration());
        AssertFullSchema(db, "S3 update path");
    }
    catch (Exception ex) { Check(false, $"S3 threw: {ex.Message}"); }
}

// ---------- S4: legacy AmazonUrl rows are moved into AffiliateUrl ----------
if (mode != "old")
{
    Console.WriteLine("S4 legacy AmazonUrl -> AffiliateUrl data migration");
    var db = NewDb("s4");
    CreateOldSchema(db, withImageUrl: true);
    Exec(db, "INSERT INTO TK_Deals_Deal (Asin, ProductName, ImageUrl, Description, CategoryId, AmazonUrl, AffiliateUrl, DiscountType, DiscountPercent, CouponCode, Source, Status, StartDate, ExpireDate, CreatedOnUtc) VALUES ('B0TEST0001', 'Legacy deal', '', '', 0, 'https://www.amazon.com/dp/B0TEST0001', '', 0, 0, '', 'manual', 1, '2026-12-01', '2027-01-31', '2026-12-01')");
    Exec(db, "INSERT INTO TK_Deals_Deal (Asin, ProductName, ImageUrl, Description, CategoryId, AmazonUrl, AffiliateUrl, DiscountType, DiscountPercent, CouponCode, Source, Status, StartDate, ExpireDate, CreatedOnUtc) VALUES ('', 'Woot deal', '', '', 0, 'https://www.amazon.com/dp/IGNORED', 'https://home.woot.com/offers/x', 0, 0, '', 'manual', 1, '2026-12-01', '2027-01-31', '2026-12-01')");
    var runner = BuildRunner(db);
    try
    {
        runner.Up(new SchemaMigration());
        runner.Up(new ImageUrlMigration());
        runner.Up(new SeNameMigration());
        runner.Up(new DealFieldsMigration());
        runner.Up(new DealLocaleMigration());
        runner.Up(new UrlConsolidationMigration());
    runner.Up(new SyncFieldsMigration());
        // idempotency: run again
        runner.Up(new UrlConsolidationMigration());
    runner.Up(new SyncFieldsMigration());

        using var conn = new SqliteConnection($"Data Source={db}");
        conn.Open();
        string Sel(string sql) { using var c = conn.CreateCommand(); c.CommandText = sql; return Convert.ToString(c.ExecuteScalar()) ?? ""; }
        var legacy = Sel("SELECT AffiliateUrl FROM TK_Deals_Deal WHERE ProductName = 'Legacy deal'");
        Check(legacy == "https://www.amazon.com/dp/B0TEST0001", "S4 legacy AmazonUrl copied into AffiliateUrl");
        var woot = Sel("SELECT AffiliateUrl FROM TK_Deals_Deal WHERE ProductName = 'Woot deal'");
        Check(woot == "https://home.woot.com/offers/x", "S4 existing AffiliateUrl not overwritten");
    }
    catch (Exception ex) { Check(false, $"S4 threw: {ex.Message}"); }
}

Console.WriteLine(failures == 0 ? $"RESULT: all checks passed (mode={mode})" : $"RESULT: {failures} FAILURES (mode={mode})");
return failures == 0 ? 0 : 1;
