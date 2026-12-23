using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using EverythingMonitor.Controls;

namespace EverythingMonitor.Views;

public sealed partial class MessageDialog : FluentWindow
{
    private const string AccentButtonStyleKey = "AccentButtonStyle";

    private readonly MessageKind _kind;

    private MessageDialog(Window? owner, Message message)
    {
        _kind = message.Kind;
        InitializeComponent();
        DataContext = message;
        Owner = owner;
        ShowInTaskbar = owner is null;
        WindowStartupLocation = owner is null ? WindowStartupLocation.CenterScreen : WindowStartupLocation.CenterOwner;

        var hasChoice = message.DeclineText is not null;
        DeclineButton.Visibility = hasChoice ? Visibility.Visible : Visibility.Collapsed;
        AcceptButton.IsCancel = !hasChoice;
        MakeDefault(message.IsDeclineDefault ? DeclineButton : AcceptButton);
    }

    internal static void Show(Window? owner, Message message) => Ask(owner, message);

    internal static bool Ask(Window? owner, Message question) => new MessageDialog(owner, question).ShowDialog() == true;

    protected override void OnContentRendered(EventArgs e)
    {
        base.OnContentRendered(e);
        SoundOf(_kind).Play();
    }

    private static SystemSound SoundOf(MessageKind kind) => kind switch
    {
        MessageKind.Information => SystemSounds.Asterisk,
        MessageKind.Warning => SystemSounds.Exclamation,
        MessageKind.Error => SystemSounds.Hand,
        _ => throw new NotSupportedException($"Unsupported message kind: {kind}"),
    };

    private void MakeDefault(Button button)
    {
        button.IsDefault = true;
        button.SetResourceReference(StyleProperty, AccentButtonStyleKey);
        FocusManager.SetFocusedElement(this, button);
    }

    private void AcceptButton_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}
