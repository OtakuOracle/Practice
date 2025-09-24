using Avalonia.Controls;
using Avalonia.Interactivity;
using TaxiOrder.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using System.Collections.ObjectModel;
using static System.Net.Mime.MediaTypeNames;
using System;

namespace TaxiOrder
{
    public partial class ViewingServices : Window
    {
        ObservableCollection<Service> services;
        public ViewingServices()
        {
            InitializeComponent();
            using var context = new VakhitovaContext();
            var dataSource = context.Services.Select(services => new Service
            {
                ServiceId = services.ServiceId,
                ServiceName = services.ServiceName,
                PricePerMinute = services.PricePerMinute,
                Logo = services.Logo,

            });
            services = new ObservableCollection<Service>(dataSource);
            ServiceBox.ItemsSource = services;
        }
    }

 


    public class Services() : Service
    {
        Bitmap? Image
        {
            get
            {
                try
                {
                    return new Bitmap(Logo);

                }
                catch
                {
                    return null;
                }

            }
        }
    }
}