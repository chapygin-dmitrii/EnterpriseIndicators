
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace EnterpriseIndicators;

public partial class SettingsWindow : Window
{
    public string SelectedBackground { get; private set; } = "Светлый";
    public int SelectedWidth { get; private set; } = 750;
    public bool IsApplied { get; private set; } = false;

    public SettingsWindow()
    {
        InitializeComponent();
    }

    private void ApplyButton_Click(object? sender, RoutedEventArgs e)
    {
        if (!int.TryParse(WidthTextBox.Text, out int width) ||
            width < 650 || width > 1500)
        {
            WidthTextBox.Text = "750";
            return;
        }

        if (BackgroundComboBox.SelectedItem is ComboBoxItem item)
        {
            SelectedBackground = item.Content?.ToString() ?? "Светлый";
        }

        SelectedWidth = width;
        IsApplied = true;

        Close();
    }

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        IsApplied = false;
        Close();
    }
}
