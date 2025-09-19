using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using TaxiOrder.Models;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using TaxiOrder;

namespace TaxiOrder;

public partial class CreateOrder : Window, INotifyPropertyChanged, IReactiveObject, INotifyPropertyChanging
{
    private readonly VakhitovaContext _context = new();
    public ObservableCollection<Client> ClientList { get; } = new();
    public ObservableCollection<Service> ServiceList { get; } = new();
    public ObservableCollection<ServiceWithTime> BasketServices { get; } = new();

    public class ServiceWithTime : Service
    {
        public int TimeInMinutes { get; set; } = 15;
        public string CurrentStatus { get; set; } = "Новая услуга";
    }

    private Client _chosenClient;
    public Client ChosenClient
    {
        get => _chosenClient;
        set => this.RaiseAndSetIfChanged(ref _chosenClient, value);
    }

    private Service _chosenService;
    public Service ChosenService
    {
        get => _chosenService;
        set => this.RaiseAndSetIfChanged(ref _chosenService, value);
    }

    private int _minutesSelected = 15;
    public int MinutesSelected
    {
        get => _minutesSelected;
        set => this.RaiseAndSetIfChanged(ref _minutesSelected, value);
    }

    public event PropertyChangedEventHandler PropertyChanged;
    public event PropertyChangingEventHandler PropertyChanging;

    void IReactiveObject.RaisePropertyChanged(PropertyChangedEventArgs args) => PropertyChanged?.Invoke(this, args);
    void IReactiveObject.RaisePropertyChanging(PropertyChangingEventArgs args) => PropertyChanging?.Invoke(this, args);

    public CreateOrder()
    {
        InitializeComponent();
        DataContext = this;
        LoadInitialData();
        OrderNumberField.Text = "Генерация при оформлении"; //сделать 3 значный код
    }

    private async void LoadInitialData()
    {
        try
        {
            await _context.Clients.LoadAsync();
            await _context.Services.LoadAsync();
            ClientList.Clear();
            ServiceList.Clear();
            foreach (var cl in _context.Clients.Local.ToList())
                ClientList.Add(cl);
            foreach (var svc in _context.Services.Local.ToList())
                ServiceList.Add(svc);
        }
        catch (Exception ex)
        {
            InfoText.Text = $"Ошибка при загрузке: {ex.Message}";
        }
    }


    private async void AddClientClick(object sender, RoutedEventArgs e)
    {
        var addClientWindow = new AddClient();
        var resultClient = await addClientWindow.ShowDialog<Client>(this);
        if (resultClient != null)
        {
            try
            {
                _context.Clients.Add(resultClient);
                await _context.SaveChangesAsync();
                ClientList.Add(resultClient);
                ChosenClient = resultClient;
            }
            catch (Exception ex)
            {
                InfoText.Text = $"Ошибка добавления клиента: {ex.Message}";
            }
        }
    }



    //ДОБАВИТЬ КЛИЕНТА, убрать генерацию при оформлении, добавить добавление адреса, дату, время


    private void AddServiceClick(object sender, RoutedEventArgs e)
    {
        if (ChosenService != null)
        {
            if (BasketServices.All(s => s.ServiceId != ChosenService.ServiceId))
            {
                BasketServices.Add(new ServiceWithTime
                {
                    ServiceId = ChosenService.ServiceId,
                    ServiceName = ChosenService.ServiceName,
                    PricePerMinute = ChosenService.PricePerMinute,
                    TimeInMinutes = MinutesSelected,
                    CurrentStatus = "Новая услуга"
                });
            }
            else
            {
                InfoText.Text = "Такая услуга уже выбрана";
            }
        }
    }

    private void RemoveServiceClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is ServiceWithTime svc)
            BasketServices.Remove(svc);
    }

    private async void CompleteOrderClick(object sender, RoutedEventArgs e)
    {
        if (ChosenClient == null)
        {
            InfoText.Text = "Не выбран клиент";
            return;
        }
        if (BasketServices.Count == 0)
        {
            InfoText.Text = "Не выбраны услуги";
            return;
        }

        try
        {
            string generatedOrderNum = $"{new Random().Next(100, 999)}";
            var newOrder = new Models.Order
            {
                ClientId = ChosenClient.ClientId,
                Date = DateOnly.FromDateTime(DateTime.Now),
                Time = TimeOnly.FromDateTime(DateTime.Now),
                OrderCode = generatedOrderNum
            };

            _context.Orders.Add(newOrder);
            await _context.SaveChangesAsync();

            foreach (var svc in BasketServices)
            {
                _context.OrderServices.Add(new OrderService
                {
                    OrderId = newOrder.OrderId,
                    ServiceId = svc.ServiceId,
                    RentTime = svc.TimeInMinutes,
                    Status = "Принят"
                });
            }

            await _context.SaveChangesAsync();

            InfoText.Text = $"Заказ успешно создан. Номер заказа: {generatedOrderNum}";
            BasketServices.Clear();
            ChosenClient = null;
            OrderNumberField.Text = "Генерация при оформление";

            Close();
        }
        catch (Exception ex)
        {
            InfoText.Text = $"Ошибка при оформлении: {ex.Message}";
        }


    }
    private void OnLogoutClick(object sender, RoutedEventArgs e)
    {
        Close();
    }
}