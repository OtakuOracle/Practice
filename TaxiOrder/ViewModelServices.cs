using System.Collections.ObjectModel;
using TaxiOrder.Models;

namespace TaxiOrder
{
    public class ViewModelServices
    {
        public ObservableCollection<Service> Services { get; set; }

        public ViewModelServices()
        {
            // Инициализация коллекции услуг
            Services = new ObservableCollection<Service>
            {
                new Service { ServiceName = "Стандартное такси", PricePerMinute = 35 },
            };
        }
    }
}
