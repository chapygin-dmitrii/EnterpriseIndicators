
using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Globalization;

namespace EnterpriseIndicators;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        CalculateButton.Click += CalculateButton_Click;
        ClearButton.Click += ClearButton_Click;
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

    private void AboutMenu_Click(object? sender, RoutedEventArgs e)
    {
        ResultTextBlock.Text =
            "Показатели работы предприятия\nПриложение предназначено для расчёта показателей предприятия.\nАвтор: Чапыгин Дмитрий Андреевич.";
    }
}
