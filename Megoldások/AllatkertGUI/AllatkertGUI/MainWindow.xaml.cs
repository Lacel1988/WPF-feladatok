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
using MySql.Data.MySqlClient;

namespace AllatkertGUI
{
    public partial class MainWindow : Window
    {
        private readonly string connectionString = "datasource = 127.0.0.1; port=3306;username=root;password=;database=allatkert;";
        private readonly MySqlConnection connection;
        List<AllatAdat> adatok = [];

        public MainWindow()
        {
            InitializeComponent();

            connection = new MySqlConnection(connectionString);
            connection.Open();

            string queryText = @"SELECT allatok.nev, allatok.faj, gondozok.nev
                                 FROM allatok
                                 INNER JOIN gondozok
                                 ON gondozok.id = allatok.gondozoId";

            MySqlCommand command = new MySqlCommand(queryText, connection);
            MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                AllatAdat item = new(reader);
                adatok.Add(item);
            }

            reader.Close();

            eredmenyTabla.ItemsSource = adatok;
            eredmenyTabla.SelectedIndex = 0;
        }
        /*
                private void Feladat4Gomb_Click(object sender, RoutedEventArgs e)
                {
                    AllatAdat kivalasztott = eredmenyTabla.SelectedItem as AllatAdat;

                    string lekerdezesSzoveg = @"SELECT gondozok.muszak
                                                FROM allatok
                                                INNER JOIN gondozok
                                                ON gondozok.id = allatok.gondozoId
                                                WHERE allatok.nev = @nev";

                    MySqlCommand command = new(lekerdezesSzoveg, connection);
                    command.Parameters.AddWithValue("@nev", kivalasztott.Nev);

                    MySqlDataReader reader = command.ExecuteReader();

                    reader.Read();
                    Feladat4Label.Content = "Műszak: " + reader.GetString(0);

                    reader.Close();
                }
        */


        private void Feladat4Gomb_Click(object sender, RoutedEventArgs e)
        {
            AllatAdat kivalasztott = eredmenyTabla.SelectedItem as AllatAdat;

            string lekerdezesSzoveg = $@"SELECT gondozok.muszak
                                 FROM allatok
                                 INNER JOIN gondozok
                                 ON gondozok.id = allatok.gondozoId
                                 WHERE allatok.nev = '{kivalasztott.Nev}'";

            MySqlCommand command = new(lekerdezesSzoveg, connection);

            MySqlDataReader reader = command.ExecuteReader();

            reader.Read();
            Feladat4Label.Content = "Műszak: " + reader.GetString(0);

            reader.Close();
        }

        private void Feladat5Gomb_Click(object sender, RoutedEventArgs e)
        {
            string lekerdezesSzoveg = @"SELECT COUNT(*)
                                        FROM allatok
                                        INNER JOIN gondozok
                                        ON gondozok.id = allatok.gondozoId
                                        WHERE gondozok.varos = 'Debrecen'";

            MySqlCommand command = new(lekerdezesSzoveg, connection);
            MySqlDataReader reader = command.ExecuteReader();

            reader.Read();
            Feladat5Label.Content = "Debreceni gondozóhoz tartozó állatok: " + reader.GetInt32(0);

            reader.Close();
        }

        private void Feladat6Gomb_Click(object sender, RoutedEventArgs e)
        {
            string lekerdezesSzoveg = @"SELECT COUNT(*)
                                        FROM allatok
                                        INNER JOIN gondozok
                                        ON gondozok.id = allatok.gondozoId
                                        WHERE gondozok.muszak = 'Reggeli'";

            MySqlCommand command = new(lekerdezesSzoveg, connection);
            MySqlDataReader reader = command.ExecuteReader();

            reader.Read();
            Feladat6Label.Content = "Reggeli műszakos állatok: " + reader.GetInt32(0);

            reader.Close();
        }

        private void Feladat7Gomb_Click(object sender, RoutedEventArgs e)
        {
            string lekerdezesSzoveg = @"SELECT COUNT(*)
                                        FROM allatok
                                        INNER JOIN gondozok
                                        ON gondozok.id = allatok.gondozoId
                                        WHERE gondozok.muszak = 'Délutáni'";

            MySqlCommand command = new(lekerdezesSzoveg, connection);
            MySqlDataReader reader = command.ExecuteReader();

            reader.Read();
            Feladat7Label.Content = "Délutáni műszakos állatok: " + reader.GetInt32(0);

            reader.Close();
        }
    }
}