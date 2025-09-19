using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using TaxiOrder.Models;
using TaxiOrder;

namespace TaxiOrder;

public partial class AddClient : Window
{
    public AddClient()
    {
        InitializeComponent();
    }

    private void AddClient_OnClick(object sender, RoutedEventArgs e)
    {
        using var context = new VakhitovaContext();
        if (string.IsNullOrWhiteSpace(FioBox.Text)
            || string.IsNullOrWhiteSpace(BirthdayBox.Text)
            || string.IsNullOrWhiteSpace(AddressBox.Text)
            || string.IsNullOrWhiteSpace(EmailBox.Text)
            || string.IsNullOrWhiteSpace(ClientCodeBox.Text)
            || string.IsNullOrWhiteSpace(TargetBox.Text)
            || string.IsNullOrWhiteSpace(PasswordBox.Text))
        {
            UserNotAdd.Text = "Пожалуйста, заполните все поля!";
            return;
        }

        try
        {
            CorrectInput();

            var NewClient = new Client
            {
                Fio = FioBox.Text.Trim(),
                Birthday = DateOnly.Parse(BirthdayBox.Text),
                Address = AddressBox.Text.Trim(),
                Email = EmailBox.Text.Trim(),
                ClientCode = int.Parse(ClientCodeBox.Text),
                Target = TargetBox.Text,
                Password = PasswordBox.Text,
                Role = 2
            };

            context.Clients.Add(NewClient);
            context.SaveChanges();

            UserAdd.Text = "Клиент успешно добавлен!";
            ClearFields();
        }
        catch (Exception ex)
        {
            UserNotAdd.Text = $"Ошибка: {ex.Message}";
        }
    }

    private void ClearFields()
    {
        FioBox.Text = "";
        BirthdayBox.Text = "";
        AddressBox.Text = "";
        EmailBox.Text = "";
        ClientCodeBox.Text = "";
        TargetBox.Text = "";
        PasswordBox.Text = "";
    }

    private void CorrectInput()
    {
        if (!EmailBox.Text.Contains("@") || !EmailBox.Text.Contains("."))
        {
            throw new ArgumentException("Email должен содержать '@' и '.'");
        }

        if (!DateOnly.TryParse(BirthdayBox.Text, out _))
        {
            throw new ArgumentException("Некорректный формат даты рождения");
        }
    }

    private void BackOnOrder(object? sender, RoutedEventArgs e)
    {
        new CreateOrder().ShowDialog(this);
    }
}
