using System;
using System.Collections.Generic;

namespace TaxiOrder.Models;

public partial class OrderService
{
    public int OrderId { get; set; }

    public int ServiceId { get; set; }

    public int RentTime { get; set; }

    public string Status { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;
}
