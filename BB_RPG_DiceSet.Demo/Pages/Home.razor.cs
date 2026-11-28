using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace BB_RPG_DiceSet.Demo.Pages;

/// <summary>
/// The demo page: the code behind Home.razor. Every roll goes through the library's public API,
/// the same way an app that installs the NuGet package would use it.
/// </summary>
public partial class Home
{
    private const int MaxHistory = 50;

    private static readonly string[] QuickPicks = ["d4", "d6", "d8", "d10", "d12", "d20", "d100", "2d6+3", "4d6", "3d10-4"];

    private readonly List<HistoryEntry> _history = [];
    private readonly List<string> _trayItems = ["d20", "2d6", "+3"];

    private string _notation = "2d6+3";
    private string? _error;
    private LastRoll? _lastRoll;

    private bool _useSeed;
    private int _seed = 42;
    private SeededRandomSource? _seededSource;
    private int _seededRolls;

    private string _trayInput = string.Empty;
    private string? _trayError;
    private IReadOnlyList<DiceResult>? _trayResults;
    private DiceResult? _trayTotal;

    private int _rollCount;

    private void RollQuickPick(string notation)
    {
        _notation = notation;
        RollNotation();
    }

    private void RollNotation()
    {
        // Parse (not TryParse) because its ArgumentException message explains what is wrong with the input
        DiceSet dice;
        try
        {
            dice = DiceSet.Parse(_notation, CurrentRandomSource());
        }
        catch (ArgumentException ex)
        {
            _error = WithoutParameterName(ex);
            _lastRoll = null;
            return;
        }

        string source = DescribeSource();
        DiceResult result = dice.RollSeparate();

        _error = null;
        _lastRoll = new LastRoll(dice.ToString(), result, dice.Min, dice.Max, Highlight(dice, result));
        AddHistory(dice.ToString(), result, source);
    }

    private void RestartSeed()
    {
        _seededSource = null;
        _seededRolls = 0;
    }

    private void AddTrayItem()
    {
        string item = _trayInput.Trim();
        if (TryCreateRollable(item, CryptoRandomSource.Instance, out _, out string? error))
        {
            _trayItems.Add(item);
            _trayInput = string.Empty;
            _trayError = null;
            ClearTrayResults();
        }
        else
        {
            _trayError = error;
        }
    }

    private void RemoveTrayItem(int index)
    {
        _trayItems.RemoveAt(index);
        ClearTrayResults();
    }

    private void ClearTray()
    {
        _trayItems.Clear();
        ClearTrayResults();
    }

    private void RollTray()
    {
        IRandomSource random = CurrentRandomSource();
        string source = DescribeSource();

        // The items were checked when they were added, so creating them again cannot fail
        var tray = new DiceSetTray();
        foreach (string item in _trayItems)
        {
            if (TryCreateRollable(item, random, out IRollable? rollable, out _))
            {
                tray.Add(rollable);
            }
        }

        // RollTray keeps one result per item; adding them up gives the same as tray.RollSeparate()
        _trayResults = tray.RollTray();
        var total = new DiceResult(_trayResults.Sum(r => r.Base), _trayResults.Sum(r => r.Bonus));
        _trayTotal = total;
        AddHistory(tray.ToString(), total, source);
    }

    private void ClearHistory()
    {
        _history.Clear();
        _rollCount = 0;
    }

    // With a seed, every roll shares one SeededRandomSource, so the sequence continues until it is restarted
    private IRandomSource CurrentRandomSource()
    {
        if (!_useSeed)
        {
            return CryptoRandomSource.Instance;
        }

        _seededSource ??= new SeededRandomSource(_seed);
        return _seededSource;
    }

    // Call right before rolling: with a seed it also counts the roll
    private string DescribeSource()
    {
        if (!_useSeed)
        {
            return "crypto";
        }

        _seededRolls++;
        return string.Create(CultureInfo.InvariantCulture, $"seed {_seed}, roll #{_seededRolls}");
    }

    private void AddHistory(string what, DiceResult result, string source)
    {
        _rollCount++;
        _history.Insert(0, new HistoryEntry(_rollCount, what, result, source));
        if (_history.Count > MaxHistory)
        {
            _history.RemoveAt(_history.Count - 1);
        }
    }

    private void ClearTrayResults()
    {
        _trayResults = null;
        _trayTotal = null;
    }

    // A tray item is either a fixed bonus with a sign ("+2", "-1") or dice notation ("d20", "2d6+1")
    private static bool TryCreateRollable(string item, IRandomSource random, [NotNullWhen(true)] out IRollable? rollable, out string? error)
    {
        if ((item.StartsWith('+') || item.StartsWith('-'))
            && int.TryParse(item, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int bonus))
        {
            rollable = new Bonus(bonus);
            error = null;
            return true;
        }

        try
        {
            rollable = DiceSet.Parse(item, random);
            error = null;
            return true;
        }
        catch (ArgumentException ex)
        {
            rollable = null;
            error = WithoutParameterName(ex);
            return false;
        }
    }

    // A natural 20 or a natural 1 on a single d20 is worth pointing out
    private static string? Highlight(DiceSet dice, DiceResult result)
    {
        if (dice.Count != 1 || dice.Sides != 20)
        {
            return null;
        }

        return result.Base switch
        {
            20 => "Natural 20!",
            1 => "Natural 1...",
            _ => null,
        };
    }

    private static string FormatBonus(int bonus) => bonus.ToString("+0;-0;0", CultureInfo.InvariantCulture);

    // ArgumentException.Message ends with " (Parameter 'notation')", which means nothing to a visitor
    private static string WithoutParameterName(ArgumentException ex)
    {
        string message = ex.Message;
        int index = ex.ParamName is null ? -1 : message.LastIndexOf(" (Parameter '", StringComparison.Ordinal);
        return index < 0 ? message : message[..index];
    }

    private sealed record LastRoll(string Notation, DiceResult Result, int Min, int Max, string? Highlight);

    private sealed record HistoryEntry(int Number, string What, DiceResult Result, string Source);
}
