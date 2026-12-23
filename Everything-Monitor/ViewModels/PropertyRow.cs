namespace EverythingMonitor.ViewModels;

/// <summary>What one indexed property costs. The shares are compared to the most expensive property.</summary>
/// <param name="PercentText">How much of the memory in use it takes.</param>
/// <param name="PercentDetails">The same in bytes.</param>
internal sealed record PropertyRow(string Name, double DataShare, double FastSortShare, string DataText, string FastSortText, string PercentText, string PercentDetails, string OptionalText);
