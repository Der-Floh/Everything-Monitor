namespace EverythingMonitor.Views;

internal sealed record Message(MessageKind Kind, string Heading, string Text, string AcceptText = "OK", string? DeclineText = null, bool IsDeclineDefault = false);
