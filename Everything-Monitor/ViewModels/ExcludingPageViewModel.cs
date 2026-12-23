using System.Windows;
using System.Windows.Input;

using EverythingMonitor.Models;
using EverythingMonitor.Services;
using EverythingMonitor.Utils;

namespace EverythingMonitor.ViewModels;

/// <summary>A page on which things can be ticked to exclude them, with what that would save.</summary>
internal abstract class ExcludingPageViewModel : PageViewModel
{
    private long _indexMemory;

    protected ExcludingPageViewModel(string title, string glyph, IndexMonitor monitor, ExcludeWorkViewModel work) : base(title, glyph)
    {
        Work = work;
        ExcludeCommand = new RelayCommand(async () => await work.ExcludeAsync(Choices), () => Choices.Count > 0 && work.Phase != ExcludePhase.Busy);
        CopyPathsCommand = new RelayCommand(() => Clipboard.SetText(string.Join(Environment.NewLine, Choices.SelectMany(choice => choice.Entries))), () => Choices.Count > 0);
        monitor.IndexRead += snapshot =>
        {
            _indexMemory = snapshot.Cost.TotalBytes;
            Show(snapshot);
            UpdateChoices();
        };
    }

    public ExcludeWorkViewModel Work { get; }

    public ICommand ExcludeCommand { get; }

    public ICommand CopyPathsCommand { get; }

    public string ChoicesText { get; private set => Set(ref field, value); } = string.Empty;

    public string SavingsText { get; private set => Set(ref field, value); } = string.Empty;

    protected IReadOnlyList<ExcludeChoice> Choices { get; private set; } = [];

    protected abstract void Show(IndexSnapshot snapshot);

    protected abstract IReadOnlyList<ExcludeChoice> FindChoices();

    protected abstract string Describe(int count);

    /// <summary>Has to be called whenever something was ticked or unticked.</summary>
    protected void UpdateChoices()
    {
        Choices = FindChoices();
        var memory = Choices.Sum(choice => choice.Memory);
        var pronoun = Choices.Count == 1 ? "it" : "them";
        ChoicesText = Choices.Count > 0 ? $"{Describe(Choices.Count)} selected, {Texts.Items(Choices.Sum(choice => choice.Items))}" : "Nothing selected";
        SavingsText = Choices.Count > 0
            ? $"Excluding {pronoun} saves about {ByteSize.Format(memory)}, {Texts.Percent(_indexMemory > 0 ? (double)memory / _indexMemory : 0)} of the index"
            : "Tick folders to see what excluding them would save";
        CommandManager.InvalidateRequerySuggested();
    }
}
