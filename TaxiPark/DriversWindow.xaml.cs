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
    /// Логика взаимодействия для DriversWindow.xaml
    /// </summary>
    public partial class DriversWindow : Window
    {
        TaxiPark_Context db = new TaxiPark_Context();
        ObservableCollection<Driver> drivers = new ObservableCollection<Driver>();
        public DriversWindow()
        {
            InitializeComponent();
            db.Drivers.Include(d => d.Cars).Include(d => d.Trips).Load();
            drivers = db.Drivers.Local.ToObservableCollection();
            DriversList.ItemsSource = drivers;

            

        }

        private void AddDrivers_Click(object sender, RoutedEventArgs e)
        {
            Driver driver = new Driver();
            AddDriverWindow w = new AddDriverWindow();
            w.DataContext = driver;
            w.ShowDialog();
            if (w.DialogResult == true)
            {
                drivers.Add(driver);
                db.SaveChanges();
            }
        }
        private void EditDriver_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if ((sender as StackPanel).DataContext is Driver driver)
            {
                AddDriverWindow w = new AddDriverWindow();
                w.DataContext = driver;
                w.ShowDialog();
                if (w.DialogResult == true)
                {
                    db.SaveChanges();
                }
            }
        }

        private void Trips_Click(object sender, RoutedEventArgs e)
        {
            TripsWindow w = new TripsWindow();
            w.ShowDialog();
        }

        private void Cars_Click(object sender, RoutedEventArgs e)
        {
            MainWindow w = new MainWindow();
            w.ShowDialog();
        }

        private void Asc_Click(object sender, RoutedEventArgs e)
        {
            drivers = new ObservableCollection<Driver>(
               drivers.OrderBy(d => d.HireDate)
            );
            DriversList.ItemsSource = drivers;
        }

        private void Desc_Click(object sender, RoutedEventArgs e)
        {
            drivers = new ObservableCollection<Driver>(
               drivers.OrderByDescending(d => d.HireDate)
            );
            DriversList.ItemsSource = drivers;
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtSearch.Text == "")
            {
                DriversList.ItemsSource = drivers;
                return;
            }

            var searchText = txtSearch.Text.ToLower();
            var list = drivers.Where(d =>
                d.FirstName.ToLower().Contains(searchText) ||
                d.LastName.ToLower().Contains(searchText) ||
                d.Phone.ToLower().Contains(searchText) ||
                d.LicenseNumber.ToLower().Contains(searchText)
            ).ToList();

            DriversList.ItemsSource = list;
        }
        private void ListStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListStatus.SelectedItem == null)
                return;

            string selectedStatus = ListStatus.SelectedItem.ToString();

            switch (selectedStatus)
            {
                case "Все водители":
                    DriversList.ItemsSource = drivers;
                    break;
                case "Активные":
                    var activeDrivers = drivers.Where(d => d.IsActive).ToList();
                    DriversList.ItemsSource = activeDrivers;
                    break;
                case "Неактивные":
                    var inactiveDrivers = drivers.Where(d => !d.IsActive).ToList();
                    DriversList.ItemsSource = inactiveDrivers;
                    break;
            }
        }

        private void ChangeStatus_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if ((sender as StackPanel).DataContext is Driver driver)
            {
                driver.IsActive = !driver.IsActive;
                db.SaveChanges();
                DriversList.ItemsSource = null;
                DriversList.ItemsSource = drivers;
            }
        }
    }
}
