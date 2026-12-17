
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.Globalization;
using System.IO;

namespace EnterpriseIndicators;

public partial class MainWindow : Window
{
    private readonly string settingsPath =
        Path.Combine(AppContext.BaseDirectory, "settings.txt");

    public MainWindow()
    {
        InitializeComponent();

        CalculateButton.Click += CalculateButton_Click;
        ClearButton.Click += ClearButton_Click;

        LoadSettings();
    }

    private void CalculateButton_Click(object? sender, RoutedEventArgs e)
    {
        string name = EnterpriseNameTextBox.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            ResultTextBlock.Text = "Ошибка: введите название предприятия.";
            return;
        }

        if (!int.TryParse(EmployeesTextBox.Text, out int employees) || employees <= 0)
        {
            ResultTextBlock.Text = "Ошибка: количество работников должно быть целым числом больше нуля.";
            return;
        }

        if (!double.TryParse(AnnualProfitTextBox.Text,
            NumberStyles.Float,
            CultureInfo.CurrentCulture,
            out double annualProfit) || annualProfit < 0)
        {
            ResultTextBlock.Text = "Ошибка: введите корректную годовую прибыль.";
            return;
        }

        double multiplier = RublesCheckBox.IsChecked == true ? 1000 : 1;
        string unit = RublesCheckBox.IsChecked == true ? "руб." : "тыс. руб.";

        if (PerEmployeeRadioButton.IsChecked == true)
        {
            double result = annualProfit / employees * multiplier;
            ResultTextBlock.Text = $"Предприятие: {name}\nПрибыль на одного работника: {result:N2} {unit}/чел.";
        }
        else if (MonthlyProfitRadioButton.IsChecked == true)
        {
            double result = annualProfit / 12 * multiplier;
            ResultTextBlock.Text = $"Предприятие: {name}\nСреднемесячная прибыль: {result:N2} {unit}";
        }
        else if (ScaleRadioButton.IsChecked == true)
        {
            ResultTextBlock.Text =
                $"Предприятие: {name}\nКоличество работников: {employees}\nМасштаб определяется по числу сотрудников. Границы категорий в задании не указаны.";
        }
    }

    private void ClearButton_Click(object? sender, RoutedEventArgs e)
    {
        EnterpriseNameTextBox.Text = "";
        EmployeesTextBox.Text = "";
        AnnualProfitTextBox.Text = "";
        PerEmployeeRadioButton.IsChecked = true;
        RublesCheckBox.IsChecked = false;
        ResultTextBlock.Text = "Здесь появится результат расчёта";
    }

    private void ClearMenu_Click(object? sender, RoutedEventArgs e)
    {
        ClearButton_Click(sender, e);
    }

    private void ExitMenu_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private async void AboutMenu_Click(object? sender, RoutedEventArgs e)
    {
        var aboutWindow = new AboutWindow();
        await aboutWindow.ShowDialog(this);
    }

    private async void SettingsMenu_Click(object? sender, RoutedEventArgs e)
    {
        var settingsWindow = new SettingsWindow();
        await settingsWindow.ShowDialog(this);

        if (settingsWindow.IsApplied)
        {
            Width = settingsWindow.SelectedWidth;
            ApplyBackground(settingsWindow.SelectedBackground);
            SaveSettings(settingsWindow.SelectedBackground, settingsWindow.SelectedWidth);
        }
    }

    private void ApplyBackground(string background)
    {
        Background = background switch
        {
            "Голубой" => Brushes.LightBlue,
            "Серый" => Brushes.LightGray,
            "Зелёный" => new SolidColorBrush(Color.Parse("#C8E6C9")),
            _ => new SolidColorBrush(Color.Parse("#C8E6C9"))
        };
    }

    private void SaveSettings(string background, int width)
    {
        try
        {
            File.WriteAllText(settingsPath, $"{background}\n{width}");
        }
        catch (Exception)
        {
            ResultTextBlock.Text = "Не удалось сохранить настройки.";
        }
    }

    private void LoadSettings()
    {
        try
        {
            if (!File.Exists(settingsPath))
                return;

            string[] lines = File.ReadAllLines(settingsPath);

            if (lines.Length < 2)
                return;

            string background = lines[0];

            if (background != "Голубой" &&
                background != "Серый" &&
                background != "Зелёный")
            {
                background = "Зелёный";
            }

            if (!int.TryParse(lines[1], out int width) ||
                width < 650 || width > 1500)
                return;

            Width = width;
            ApplyBackground(background);
        }
        catch (Exception)
        {
            ResultTextBlock.Text = "Не удалось загрузить настройки. Используются стандартные параметры.";
        }
    }
}
