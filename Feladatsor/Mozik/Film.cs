using MySql.Data.MySqlClient;

namespace FilmGUI
{
    internal class Film
    {
        public string Cim { get; set; }
        public string Nev { get; set; }
        public string Orszag { get; set; }
        public string Mufaj { get; set; }
        public int Perc { get; set; }

        public Film(MySqlDataReader reader)
        {
            Cim = reader.GetString(0);
            Nev = reader.GetString(1);
            Orszag = reader.GetString(2);
            Mufaj = reader.GetString(3);
            Perc = reader.GetInt32(4);
        }
    }
}
