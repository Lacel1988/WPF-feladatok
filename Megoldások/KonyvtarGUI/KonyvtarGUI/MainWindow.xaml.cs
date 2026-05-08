using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Windows;

namespace KonyvtarGUI
{
    public partial class MainWindow : Window
    {
        private readonly string connectionString = "datasource=127.0.0.1;port=3306;username=root;password=;database=gyakorlas1;";
        private readonly MySqlConnection connection;
        private List<Konyvtar> adatok = [];

        public MainWindow()
        {
            InitializeComponent();

            connection = new MySqlConnection(connectionString);
            connection.Open();

            string queryText = $@"SELECT konyv.cim, szerzo.nev, szerzo.orszag
                               FROM konyv 
                               INNER JOIN szerzo ON konyv.szerzoId = szerzo.id";

            MySqlCommand command = new(queryText, connection);
            MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Konyvtar uj = new(reader);
                adatok.Add(uj);
            }

            reader.Close();

            eredmenyTabla.ItemsSource = adatok;
            eredmenyTabla.SelectedIndex = 0;

        }

        private void Feladat4Button_Click(object sender, RoutedEventArgs e)
        {
            Konyvtar kivalasztott = eredmenyTabla.SelectedItem as Konyvtar;

            string lekerdezesSzoveg = $@"SELECT mufaj
                                 FROM konyv
                                 WHERE cim = '{kivalasztott.Cim}'";

            MySqlCommand command = new(lekerdezesSzoveg, connection);
            MySqlDataReader reader = command.ExecuteReader();

            reader.Read();
            label.Content = "Műfaj: " + reader.GetString(0);

            reader.Close();
        }
        private void Feladat5Button_Click(object sender, RoutedEventArgs e)
        {
            string lekerdezesSzoveg = @"SELECT COUNT(*)
                                FROM konyv
                                INNER JOIN szerzo ON konyv.szerzoId = szerzo.id
                                WHERE szerzo.orszag = 'magyar'";

            MySqlCommand command = new(lekerdezesSzoveg, connection);
            MySqlDataReader reader = command.ExecuteReader();

            reader.Read();
            label1.Content = "Magyar szerzők száma: " + reader.GetInt32(0);

            reader.Close();
        }
    }
}