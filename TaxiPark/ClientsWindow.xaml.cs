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
    /// Логика взаимодействия для ClientsWindow.xaml
    /// </summary>
    public partial class ClientsWindow : Window
    {
        TaxiPark_Context db = new TaxiPark_Context();
        ObservableCollection<Client> clients = new ObservableCollection<Client>();
        public ClientsWindow()
        {
            InitializeComponent();
            db.Clients.Include(c => c.Trips).Load();
            clients = db.Clients.Local.ToObservableCollection();
            ClientsList.ItemsSource = clients;
        }

        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            Client client = new Client();
            AddClientWindow w = new AddClientWindow();
            w.DataContext = client;
            w.ShowDialog();
            if (w.DialogResult == true)
            {
                clients.Add(client);
                db.SaveChanges();
            }
        }

        private void Trips_Click(object sender, RoutedEventArgs e)
        {
            TripsWindow w = new TripsWindow();
            w.ShowDialog();
        }

        private void Drivers_Click(object sender, RoutedEventArgs e)
        {
            DriversWindow w = new DriversWindow();
            w.ShowDialog();
        }

        private void Asc_Click(object sender, RoutedEventArgs e)
        {
            clients = new ObservableCollection<Client>(
               clients.OrderBy(c => c.RegistrationDate)
            );
            ClientsList.ItemsSource = clients;
        }

        private void Desc_Click(object sender, RoutedEventArgs e)
        {
            clients = new ObservableCollection<Client>(
               clients.OrderByDescending(c => c.RegistrationDate)
            );
            ClientsList.ItemsSource = clients;
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtSearch.Text == "")
            {
                ClientsList.ItemsSource = clients;
                return;
            }

            var searchText = txtSearch.Text.ToLower();
            var list = clients.Where(c =>
                c.FirstName.ToLower().Contains(searchText) ||
                c.LastName.ToLower().Contains(searchText) ||
                c.Phone.ToLower().Contains(searchText) ||
                c.Email.ToLower().Contains(searchText)
            ).ToList();

            ClientsList.ItemsSource = list;
        }
        private void ListActivity_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListActivity.SelectedItem == null)
                return;

            string selectedActivity = ListActivity.SelectedItem.ToString();

            switch (selectedActivity)
            {
                case "Все клиенты":
                    ClientsList.ItemsSource = clients;
                    break;
                case "Активные (поездки > 0)":
                    var activeClients = clients.Where(c => c.Trips != null && c.Trips.Count > 0).ToList();
                    ClientsList.ItemsSource = activeClients;
                    break;
                case "Новые (нет поездок)":
                    var newClients = clients.Where(c => c.Trips == null || c.Trips.Count == 0).ToList();
                    ClientsList.ItemsSource = newClients;
                    break;
            }
        }
    }
}
