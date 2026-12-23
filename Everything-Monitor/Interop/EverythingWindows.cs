using System.Text;

namespace EverythingMonitor.Interop;

/// <summary>What Everything's windows tell about it, which works without the SDK and with every version.</summary>
internal static class EverythingWindows
{
    private const string NotificationClass = "EVERYTHING_TASKBAR_NOTIFICATION";
    private const string TextWindowClass = "EVERYTHING_HELP";
    private const string InstanceNameStart = "_(";
    private const string InstanceNameEnd = ")";
    private const int LongestClassName = 256;

    private const uint GetTextMessage = 0x0D;
    private const uint GetTextLengthMessage = 0x0E;
    private const uint CloseMessage = 0x10;
    private const uint QuestionMessage = 0x400;
    private const int MajorVersionQuestion = 0;
    private const int MinorVersionQuestion = 1;
    private const int UsesAppDataQuestion = 404;
    private const uint AnswerMilliseconds = 1000;

    public static IReadOnlyList<EverythingInstance> FindInstances() =>
        [.. FindWindows().Select(window => InstanceNameOf(ClassNameOf(window)) is { } name ? new EverythingInstance(name, window) : null).OfType<EverythingInstance>()];

    public static Version? VersionOf(EverythingInstance instance) =>
        Ask(instance.Window, MajorVersionQuestion) is { } major && Ask(instance.Window, MinorVersionQuestion) is { } minor ? new Version(major, minor) : null;

    public static bool UsesAppData(EverythingInstance instance) => Ask(instance.Window, UsesAppDataQuestion) == 1;

    public static int ProcessIdOf(EverythingInstance instance)
    {
        NativeMethods.GetWindowThreadProcessId(instance.Window, out var processId);
        return processId;
    }

    public static IReadOnlyList<IntPtr> FindVisible(int processId) =>
        [.. FindWindows().Where(window => NativeMethods.IsWindowVisible(window) && NativeMethods.GetWindowThreadProcessId(window, out var owner) != 0 && owner == processId)];

    /// <summary>The windows in which Everything shows its statistics, and also its help.</summary>
    public static IEnumerable<IntPtr> FindTextWindows(int processId) => FindVisible(processId).Where(window => ClassNameOf(window).StartsWith(TextWindowClass, StringComparison.Ordinal));

    public static string? ReadText(IntPtr textWindow)
    {
        var textBox = NativeMethods.FindWindowEx(textWindow, IntPtr.Zero, "Edit", null);
        if (textBox == IntPtr.Zero || Send(textBox, GetTextLengthMessage, 0) is not { } length)
            return null;

        var text = new StringBuilder(length + 1);
        var isAnswered = NativeMethods.GetTextTimeout(textBox, GetTextMessage, (IntPtr)text.Capacity, text, NativeMethods.AbortIfHung, AnswerMilliseconds, out _) != IntPtr.Zero;
        return isAnswered ? text.ToString() : null;
    }

    public static void Close(IntPtr window) => NativeMethods.PostMessage(window, CloseMessage, IntPtr.Zero, IntPtr.Zero);

    private static int? Ask(IntPtr window, int question) => Send(window, QuestionMessage, question);

    private static int? Send(IntPtr window, uint message, int parameter) =>
        NativeMethods.SendMessageTimeout(window, message, (IntPtr)parameter, IntPtr.Zero, NativeMethods.AbortIfHung, AnswerMilliseconds, out var answer) == IntPtr.Zero ? null : (int)answer;

    private static List<IntPtr> FindWindows()
    {
        List<IntPtr> windows = [];
        NativeMethods.EnumWindows((window, _) =>
        {
            windows.Add(window);
            return true;
        }, IntPtr.Zero);
        return windows;
    }

    private static string ClassNameOf(IntPtr window)
    {
        var name = new StringBuilder(LongestClassName);
        NativeMethods.GetClassName(window, name, name.Capacity);
        return name.ToString();
    }

    private static string? InstanceNameOf(string className)
    {
        if (className == NotificationClass)
            return string.Empty;

        var start = NotificationClass + InstanceNameStart;
        return className.StartsWith(start, StringComparison.Ordinal) && className.EndsWith(InstanceNameEnd, StringComparison.Ordinal)
            ? className.Substring(start.Length, className.Length - start.Length - InstanceNameEnd.Length)
            : null;
    }
}
