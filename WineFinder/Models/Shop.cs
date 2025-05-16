using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WineFinder.Models
{
    internal class Shop
    {
        [PrimaryKey, AutoIncrement]
        public int ShopID { get; set; }
        public string ?ShopName { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public string ?City { get; set; }
    }
}
