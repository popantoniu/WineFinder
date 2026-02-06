
using SQLite;

namespace VinSiPlec.Models
{
    [Table("WineShops")]
    public class WineShops
    {
        [PrimaryKey, AutoIncrement]
        public int WineShopID { get; set; }
        [MaxLength(100)]
        public string? WineShopName { get; set; } = string.Empty;
        [MaxLength(200)]
        public string? WineShopAddress { get; set; } = string.Empty;
        [NotNull]
        public double Latitude { get; set; }
        [NotNull]
        public double Longitude { get; set; }
        [MaxLength(20)]
        public string? PhoneNumber {  get; set; }
        [MaxLength(100)]
        public string? Email {  get; set; }
        [Ignore]
        public List<Wine> Wines { get; set; } = new List<Wine>();
        

    }
}
