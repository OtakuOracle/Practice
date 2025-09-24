using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;

namespace TaxiOrder.Models;

public partial class Service
{
    public int ServiceId { get; set; }

    public string? ServiceName { get; set; }

    public int PricePerMinute { get; set; }

    public string? Logo { get; set; }

    public virtual ICollection<OrderService> OrderServices { get; set; } = new List<OrderService>();
}
