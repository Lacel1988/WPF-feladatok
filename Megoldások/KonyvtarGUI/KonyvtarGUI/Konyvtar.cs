using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KonyvtarGUI
{
    internal class Konyvtar
    {
        public string Cim { get; set; }
        public string SzerzoNev { get; set; }
        public string Orszag { get; set; }

        public Konyvtar(MySqlDataReader reader)
        {
            Cim = reader.GetString(0);
            SzerzoNev = reader.GetString(1);
            Orszag = reader.GetString(2);
        }
    }
}

