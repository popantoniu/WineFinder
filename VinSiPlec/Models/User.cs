using SQLite;
using System.ComponentModel;

namespace VinSiPlec.Models
{
    [Table("Users")]
    public class User : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        [PrimaryKey, AutoIncrement]
        public int UserID { get; set; }
        [MaxLength(50), Unique]
        public string? Username { get; set; }
        [MaxLength(100)]
        public string? Email { get; set; }
        // Store hashed password
        public string? PasswordHash{ get; set; }
        public string? Salt { get; set; }
        public DateTime CreatedAt { get; set; }
        private string _role = "User"; // Default role
        public string Role { get; set; } = "User";
    }
}
