using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otoyıkama1
{
    internal class MySqlBaglantisi
    {
        public MySqlConnection Baglanti()
        {
            string baglantiAdresi = "Server=localhost;Database=otoyikama_db;Uid=root;Pwd=;";
            MySqlConnection baglan = new MySqlConnection(baglantiAdresi);
            baglan.Open();
            return baglan;
        }
    }
}
