using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using TaxiPark.Models;

namespace TaxiPark
{
    /// <summary>
    /// Логика взаимодействия для TripsWindow.xaml
    /// </summary>
    public partial class TripsWindow : Window
    {
        TaxiPark_Context db = new TaxiPark_Context();
        ObservableCollection<Trip> trips = new ObservableCollection<Trip>();
        public TripsWindow()
        {
            InitializeComponent();
            db.Trips
              .Include(t => t.Client)
              .Include(t => t.Driver)
              .Include(t => t.Car)
              .Load();

            trips = db.Trips.Local.ToObservableCollection();
            TripsList.ItemsSource = trips;

          
        }

        private void AddTrip_Click(object sender, RoutedEventArgs e)
        {
            Trip trip = new Trip();
            AddTripWindow w = new AddTripWindow();
            w.DataContext = trip;
            w.ShowDialog();
            if (w.DialogResult == true)
            {
                trips.Add(trip);
                db.SaveChanges();
            }
        }

        private void Drivers_Click(object sender, RoutedEventArgs e)
        {
            DriversWindow w = new DriversWindow();
            w.ShowDialog();
        }

        private void Clients_Click(object sender, RoutedEventArgs e)
        {
            ClientsWindow w = new ClientsWindow();
            w.ShowDialog();
        }

        private void Asc_Click(object sender, RoutedEventArgs e)
        {
            trips = new ObservableCollection<Trip>(
               trips.OrderBy(t => t.PickupTime)
            );
            TripsList.ItemsSource = trips;
        }

        private void Desc_Click(object sender, RoutedEventArgs e)
        {
            trips = new ObservableCollection<Trip>(
               trips.OrderByDescending(t => t.PickupTime)
            );
            TripsList.ItemsSource = trips;
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtSearch.Text == "")
            {
                TripsList.ItemsSource = trips;
                return;
            }

            var searchText = txtSearch.Text.ToLower();
            var list = trips.Where(t =>
                (t.Client != null && t.Client.FirstName.ToLower().Contains(searchText)) ||
                (t.Client != null && t.Client.LastName.ToLower().Contains(searchText)) ||
                (t.Driver != null && t.Driver.FirstName.ToLower().Contains(searchText)) ||
                (t.Driver != null && t.Driver.LastName.ToLower().Contains(searchText)) ||
                (t.Car != null && t.Car.LicensePlate.ToLower().Contains(searchText)) ||
                t.PickupLocation.ToLower().Contains(searchText) ||
                t.DropoffLocation.ToLower().Contains(searchText) ||
                t.Status.ToLower().Contains(searchText)
            ).ToList();

            TripsList.ItemsSource = list;
        }
        private void ListStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListStatus.SelectedItem == null)
                return;

            string selectedStatus = ListStatus.SelectedItem.ToString();

            switch (selectedStatus)
            {
                case "Все поездки":
                    TripsList.ItemsSource = trips;
                    break;
                case "Завершенные":
                    var completedTrips = trips.Where(t => t.Status == "Completed" || t.Status == "Завершенные").ToList();
                    TripsList.ItemsSource = completedTrips;
                    break;
                case "В процессе":
                    var inProgressTrips = trips.Where(t =>
                        t.Status == "InProgress" ||
                        t.Status == "В процессе" ||
                        t.Status == "Requested" ||
                        t.Status == "Accepted").ToList();
                    TripsList.ItemsSource = inProgressTrips;
                    break;
                case "Отмененные":
                    var cancelledTrips = trips.Where(t => t.Status == "Cancelled" || t.Status == "Отмененные").ToList();
                    TripsList.ItemsSource = cancelledTrips;
                    break;
                default:
                    // Для английских статусов из базы данных
                    var statusTrips = trips.Where(t => t.Status == selectedStatus).ToList();
                    TripsList.ItemsSource = statusTrips;
                    break;
            }
        }
    }
}
