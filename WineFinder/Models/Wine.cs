using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WineFinder.Models
{
    internal class Wine
    {
        [PrimaryKey, AutoIncrement]
        public int WineID { get; set; }
        public string? Name { get; set; }

        public string? Brand { get; set; }

        public string? Color { get; set; }
        public string? Price { get; set; }
        public int ShopId {  get; set; }
    }
}
