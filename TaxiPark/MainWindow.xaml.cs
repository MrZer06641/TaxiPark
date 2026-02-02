using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TaxiPark.Models;

namespace TaxiPark
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        TaxiPark_Context db = new TaxiPark_Context();
        ObservableCollection<Car> cars = new ObservableCollection<Car>();
        public MainWindow()
        {
            InitializeComponent();
            db.Cars.Load();
            cars = db.Cars.Local.ToObservableCollection();
            CarsList.ItemsSource = cars;

            // Заполняем список типов автомобилей для фильтрации
            List<string> vehicleTypes = new List<string>();
            vehicleTypes.Add("Все типы");
            vehicleTypes.Add("Седан");
            vehicleTypes.Add("Хэтчбек");
            vehicleTypes.Add("Универсал");
            vehicleTypes.Add("Минивэн");
            vehicleTypes.Add("Внедорожник");
            vehicleTypes.Add("Электромобиль");

            ListVehicleType.ItemsSource = vehicleTypes;
            ListVehicleType.SelectedIndex = 0;
        }
        private void EditCar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if ((sender as StackPanel).DataContext is Car car)
            {
                AddCarWindow w = new AddCarWindow();
                w.DataContext = car;
                w.ShowDialog();
                if (w.DialogResult == true)
                {
                    db.SaveChanges();
                }
            }
        }

        private void Asc_Click(object sender, RoutedEventArgs e)
        {
            cars = new ObservableCollection<Car>(
               cars.OrderBy(c => c.Year)
            );
            CarsList.ItemsSource = cars;
        }

        private void Desc_Click(object sender, RoutedEventArgs e)
        {
            cars = new ObservableCollection<Car>(
               cars.OrderByDescending(c => c.Year)
            );
            CarsList.ItemsSource = cars;
        }
        private void ListVehicleType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListVehicleType.SelectedItem == null)
                return;

            if (ListVehicleType.SelectedItem.ToString() == "Все типы")
            {
                CarsList.ItemsSource = cars;
                return;
            }

            var list = cars.Where(c =>
                c.VehicleType == ListVehicleType.SelectedItem.ToString()
            ).ToList();

            CarsList.ItemsSource = list;
        }
        private void ChangeStatus_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if ((sender as StackPanel).DataContext is Car car)
            {
                car.IsActive = !car.IsActive;
                db.SaveChanges();
                CarsList.ItemsSource = null;
                CarsList.ItemsSource = cars;
            }
        }

        private void AddCar_Click(object sender, RoutedEventArgs e)
        {
            Car car = new Car();
            AddCarWindow w = new AddCarWindow();
            w.DataContext = car;
            w.ShowDialog();
            if (w.DialogResult == true)
            {
                cars.Add(car);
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

        private void Clients_Click(object sender, RoutedEventArgs e)
        {
            ClientsWindow w = new ClientsWindow();
            w.ShowDialog();

        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtSearch.Text == "")
            {
                CarsList.ItemsSource = cars;
                return;
            }

            var searchText = txtSearch.Text.ToLower();
            var list = cars.Where(c =>
                c.LicensePlate.ToLower().Contains(searchText) ||
                c.Brand.ToLower().Contains(searchText) ||
                c.Model.ToLower().Contains(searchText) ||
                c.Color.ToLower().Contains(searchText) ||
                c.VehicleType.ToLower().Contains(searchText)
            ).ToList();

            CarsList.ItemsSource = list;
        }
    }
}