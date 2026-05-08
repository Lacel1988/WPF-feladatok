using MySql.Data.MySqlClient;

namespace AllatkertGUI
{
    internal class AllatAdat
    {
        public string Nev { get; set; }
        public string Faj { get; set; }
        public string GondozoNev { get; set; }

        public AllatAdat(MySqlDataReader reader)
        {
            Nev = reader.GetString(0);
            Faj = reader.GetString(1);
            GondozoNev = reader.GetString(2);
        }
    }
}
