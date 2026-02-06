using SQLite;
using VinSiPlec.Models;

namespace VinSiPlec.Models
{
    [Table("Wines")]
    public class Wine
    {
        [PrimaryKey, AutoIncrement]
        public int WineID { get; set; }

        [MaxLength(100)]
        public string? WineName { get; set; }

        [MaxLength(100)]
        public string? WineBrand { get; set; }
        [MaxLength(50)]
        public string? WineColor    { get; set; }
        [MaxLength(50)]
        public string? WineType { get; set; }
        [NotNull]
        public double WinePrice    { get; set; }
        [NotNull]
        public int ShopId { get; set; }


        public int Stock { get; set; } = 25;

        [Ignore]
        public WineShops? Shop { get; set; }


    }
}
