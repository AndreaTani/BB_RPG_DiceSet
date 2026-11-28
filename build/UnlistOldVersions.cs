// Unlists old versions of the BB_RPG_DiceSet package on nuget.org, keeping only the versions given.
//
// Usage:
//   dotnet run build/UnlistOldVersions.cs -- [--dry-run] <version to keep> [<version to keep> ...]
//   e.g. dotnet run build/UnlistOldVersions.cs -- 2.0.0 1.2.2
//
// It reads every version and its "listed" flag from the NuGet registration API, and for each listed
// version that is not kept it sends DELETE https://www.nuget.org/api/v2/package/BB_RPG_DiceSet/<version>,
// which on nuget.org unlists the version (it stays downloadable for anyone who already depends on it).
// The API key comes from the NUGET_API_KEY environment variable; --dry-run only prints what it would do
// and needs no key. A version that fails to unlist is reported as a warning and the others still run.
// Exit codes: 0 done (possibly with warnings), 1 bad arguments, missing key or registration not readable.

using System.Net;
using System.Text.Json;

const string PackageId = "BB_RPG_DiceSet";

// The SemVer 2.0 hive lists every version, including prereleases such as 2.0.0-preview.1
var registrationIndex = new Uri($"https://api.nuget.org/v3/registration5-gz-semver2/{PackageId.ToLowerInvariant()}/index.json");

bool dryRun = args.Contains("--dry-run");
var keep = new HashSet<string>(args.Where(a => a != "--dry-run"), StringComparer.OrdinalIgnoreCase);

if (keep.Count == 0)
{
    Console.Error.WriteLine("Usage: dotnet run build/UnlistOldVersions.cs -- [--dry-run] <version to keep> [<version to keep> ...]");
    return 1;
}

string? apiKey = Environment.GetEnvironmentVariable("NUGET_API_KEY");
if (!dryRun && string.IsNullOrWhiteSpace(apiKey))
{
    Console.Error.WriteLine("::error::NUGET_API_KEY is not set; nothing was unlisted.");
    return 1;
}

using var http = new HttpClient(new HttpClientHandler { AutomaticDecompression = DecompressionMethods.All });
http.DefaultRequestHeaders.UserAgent.ParseAdd("BB_RPG_DiceSet-release-workflow");

List<(string Version, bool Listed)> versions;
try
{
    versions = await ReadVersionsAsync(http, registrationIndex);
}
catch (Exception ex) when (ex is HttpRequestException or JsonException or KeyNotFoundException or InvalidOperationException)
{
    Console.Error.WriteLine($"::error::Could not read the versions of {PackageId} from {registrationIndex}: {ex.Message}");
    return 1;
}

Console.WriteLine($"{PackageId} on nuget.org ({(dryRun ? "dry run" : "for real")}), keeping: {string.Join(", ", keep)}");

int unlisted = 0;
int failed = 0;
foreach ((string version, bool listed) in versions)
{
    if (keep.Contains(version))
    {
        Console.WriteLine($"  {version,-20} keep{(listed ? string.Empty : " (currently unlisted, left as is)")}");
        continue;
    }

    if (!listed)
    {
        Console.WriteLine($"  {version,-20} already unlisted");
        continue;
    }

    if (dryRun)
    {
        Console.WriteLine($"  {version,-20} would unlist");
        continue;
    }

    using var request = new HttpRequestMessage(HttpMethod.Delete, new Uri($"https://www.nuget.org/api/v2/package/{PackageId}/{version}"));
    request.Headers.Add("X-NuGet-ApiKey", apiKey);

    try
    {
        using HttpResponseMessage response = await http.SendAsync(request);
        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine($"  {version,-20} unlisted");
            unlisted++;
        }
        else
        {
            Console.WriteLine($"::warning::Could not unlist {PackageId} {version}: HTTP {(int)response.StatusCode} {response.ReasonPhrase}");
            failed++;
        }
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"::warning::Could not unlist {PackageId} {version}: {ex.Message}");
        failed++;
    }
}

Console.WriteLine(dryRun ? "Dry run: nothing was changed." : $"Unlisted {unlisted} version(s), {failed} failure(s).");
return 0;

// Reads every version and whether it is listed; pages that are not inline are fetched by their @id
static async Task<List<(string Version, bool Listed)>> ReadVersionsAsync(HttpClient http, Uri index)
{
    var result = new List<(string Version, bool Listed)>();

    using var root = JsonDocument.Parse(await http.GetStringAsync(index));
    foreach (JsonElement page in root.RootElement.GetProperty("items").EnumerateArray())
    {
        if (page.TryGetProperty("items", out JsonElement leaves))
        {
            AddLeaves(leaves, result);
            continue;
        }

        var pageUri = new Uri(page.GetProperty("@id").GetString()!);
        using var pageDocument = JsonDocument.Parse(await http.GetStringAsync(pageUri));
        AddLeaves(pageDocument.RootElement.GetProperty("items"), result);
    }

    return result;
}

static void AddLeaves(JsonElement leaves, List<(string Version, bool Listed)> result)
{
    foreach (JsonElement leaf in leaves.EnumerateArray())
    {
        JsonElement entry = leaf.GetProperty("catalogEntry");
        string version = entry.GetProperty("version").GetString()!;

        // "listed" is missing for packages that were never unlisted
        bool listed = !entry.TryGetProperty("listed", out JsonElement listedElement) || listedElement.GetBoolean();
        result.Add((version, listed));
    }
}
