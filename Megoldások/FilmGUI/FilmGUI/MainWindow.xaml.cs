using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Windows;

namespace FilmGUI
{
    public partial class MainWindow : Window
    {
        private readonly string connectionString = "datasource=127.0.0.1;port=3306;username=root;password=;database=mozik;";
        private readonly MySqlConnection connection;
        private List<Film> adatok = [];

        public MainWindow()
        {
            InitializeComponent();

            connection = new MySqlConnection(connectionString);
            connection.Open();

            string queryText = @"SELECT film.cim, rendezo.nev, rendezo.orszag
                                 FROM film
                                 INNER JOIN rendezo ON film.rendezoId = rendezo.id
                                 ORDER BY film.id";

            MySqlCommand command = new(queryText, connection);
            MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Film uj = new(reader);
                adatok.Add(uj);
            }

            reader.Close();

            eredmenyTabla.ItemsSource = adatok;
            eredmenyTabla.SelectedIndex = 0;
        }

        private void Feladat4Gomb_Click(object sender, RoutedEventArgs e)
        {
            Film kivalasztott = eredmenyTabla.SelectedItem as Film;

            string lekerdezesSzoveg = $@"SELECT mufaj FROM film WHERE cim = '{kivalasztott.Cim}'";

            MySqlCommand command = new(lekerdezesSzoveg, connection);
            MySqlDataReader reader = command.ExecuteReader();

            reader.Read();
            Feladat4Label.Content = "Műfaj: " + reader.GetString(0);

            reader.Close();
        }

        private void Feladat5Gomb_Click(object sender, RoutedEventArgs e)
        {
            string lekerdezesSzoveg = @"SELECT COUNT(*) FROM film INNER JOIN rendezo ON film.rendezoId = rendezo.id WHERE orszag = 'amerikai'";

            MySqlCommand command = new(lekerdezesSzoveg, connection);
            MySqlDataReader reader = command.ExecuteReader();

            reader.Read();
            Feladat5Label.Content = "Amerikai rendezők száma: " + reader.GetInt32(0);

            reader.Close();
        }
    }
}