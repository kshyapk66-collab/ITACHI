using OneEyeGod.Core;
using OneEyeGod.Service;

namespace OneEyeGod.Tests;

/// <summary>The eight abilities added 24 Dec 2026: data analysis, habits, sync, memory ranking.</summary>
public class AbilityTests : IDisposable
{
    readonly string _dir = Path.Combine(Path.GetTempPath(), "one-eye-god-ability-" + Guid.NewGuid().ToString("n"));
    readonly Kernel k;
    public AbilityTests() { Directory.CreateDirectory(_dir); k = new(Path.Combine(_dir, "data"), minds: _ => [new Scripted("local")]); }
    public void Dispose() { k.Dispose(); try { Directory.Delete(_dir, true); } catch (IOException) { } }

    [Fact]
    public void Csv_analysis_computes_real_numbers_and_a_chart()
    {
        var csv = "day,views,likes\nmon,100,10\ntue,200,20\nwed,300,30\nthu,400,40\n";
        var r = DataAnalysis.AnalyzeText("views.csv", csv);
        Assert.Contains("4 rows", r.Text);
        Assert.Contains("mean 250", r.Text);
        Assert.Contains("total 1,000", r.Text);
        Assert.Contains("correlation 1.00", r.Text);
        Assert.NotNull(r.ChartHtml);
        Assert.Contains("<svg", r.ChartHtml);
        Assert.DoesNotContain("<script", r.ChartHtml);
    }

    [Fact]
    public void Json_analysis_and_group_sums()
    {
        var json = """[{"city":"pune","sales":10},{"city":"pune","sales":30},{"city":"delhi","sales":20},{"city":"delhi","sales":40}]""";
        var r = DataAnalysis.AnalyzeText("sales.json", json, "city");
        Assert.Contains("sales by city", r.Text);
        Assert.Contains("delhi 60", r.Text);
        Assert.Contains("pune 40", r.Text);
    }

    [Fact]
    public void Quoted_csv_cells_keep_their_commas()
    {
        var r = DataAnalysis.AnalyzeText("x.csv", "name,amount\n\"a, b\",5\n\"c\",7\n\"d\",9\n");
        Assert.Contains("3 rows", r.Text);
        Assert.Contains("mean 7", r.Text);
    }

    [Fact]
    public void Habits_predict_from_sequence_and_stay_quiet_without_a_pattern()
    {
        var now = DateTimeOffset.Now;
        var history = new List<(DateTimeOffset, string)>();
        for (var i = 0; i < 5; i++)
        {
            history.Add((now.AddDays(-i - 1), "app.open"));
            history.Add((now.AddDays(-i - 1).AddMinutes(2), "deep"));
        }
        history.Add((now, "app.open"));
        var guess = Habits.Predict(history, now);
        Assert.NotNull(guess);
        Assert.Equal("deep", guess.Intent);
        Assert.Null(Habits.Predict([(now, "deep")], now));
    }

    [Fact]
    public void Sync_round_trip_merges_and_holds_back_contradictions()
    {
        var folder = Path.Combine(_dir, "sync");
        var owner = k.Memory.Entity("person", "Owner");
        k.Memory.Learn(owner.Id, "city", "Mumbai", Certainty.Confirmed, 1, Origin.Owner, "you told me");
        var said = SyncData.Export(k, folder);
        Assert.Contains("Synced out", said);
        Assert.True(File.Exists(Path.Combine(folder, SyncData.FileName)));

        // A contradicting synced fact must not overwrite the owner's confirmed one.
        var file = Path.Combine(folder, SyncData.FileName);
        File.WriteAllText(file, File.ReadAllText(file).Replace("Mumbai", "Delhi"));
        var back = SyncData.Import(k, folder);
        Assert.Contains("held back", back);
        Assert.Equal("Mumbai", k.Memory.Current(owner.Id, "city")!.Value);
    }

    [Fact]
    public void Memory_search_ranks_owner_facts_and_falls_back_to_substring()
    {
        var owner = k.Memory.Entity("person", "Owner");
        k.Memory.Learn(owner.Id, "favourite game", "BGMI", Certainty.Confirmed, 1, Origin.Owner, "you told me");
        var hits = k.Memory.Search("favourite game");
        Assert.Contains(hits, h => h.Fact.Value == "BGMI");
        // Partial word: FTS prefix should still find it.
        Assert.Contains(k.Memory.Search("favour"), h => h.Fact.Value == "BGMI");
    }
}
