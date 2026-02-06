using VinSiPlec.Models;
using System.Security.Cryptography;
using System.Text;
using SQLite;

namespace VinSiPlec.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;
        public DatabaseService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<User>().Wait();
            _database.CreateTableAsync<Wine>().Wait();
            _database.CreateTableAsync<WineShops>().Wait();
        }

        public async Task MigrateDatabase()
        {
            try
            {
                
                var tableInfo = await _database.QueryAsync<dynamic>("PRAGMA table_info(Wines)");
                bool stockColumnExists = tableInfo.Any(column => column.name == "Stock");

                if (!stockColumnExists)
                {
                    
                    await _database.ExecuteAsync("ALTER TABLE Wines ADD COLUMN Stock INTEGER NOT NULL DEFAULT 0");
                }
            }
            catch (Exception ex)
            {
               
                System.Diagnostics.Debug.WriteLine($"Migration error: {ex.Message}");
            }
        }

        public async Task UpdateStockWithSQL()
        {
           
            await MigrateDatabase();

            try
            {
               
                var updateQueries = new[]
                {
                    "UPDATE Wines SET Stock = 25 WHERE WineName = 'Constantin Premium Red Blend'",
                    "UPDATE Wines SET Stock = 18 WHERE WineName = 'Carassia Blanc de Blancs'",
                    "UPDATE Wines SET Stock = 12 WHERE WineName = 'COLLET - Espirit Couture'",
                    "UPDATE Wines SET Stock = 30 WHERE WineName = 'Bacanta Special Edition - Traminer Roz 2022'",
                    "UPDATE Wines SET Stock = 15 WHERE WineName = 'Premier Cru Fourchaume'",
                    "UPDATE Wines SET Stock = 8 WHERE WineName = 'Amarone Della Valpolicella Pietro Dal Cero'",
                    "UPDATE Wines SET Stock = 22 WHERE WineName = 'FN14'",
                    "UPDATE Wines SET Stock = 35 WHERE WineName = 'Domaine Ceptura Rose'",
                    "UPDATE Wines SET Stock = 10 WHERE WineName = 'A. Gere MERLOT 2015'",
                    "UPDATE Wines SET Stock = 40 WHERE WineName = 'Arpad-hegy Pince'",
                    "UPDATE Wines SET Stock = 5 WHERE WineName = 'Chateau La Gaffeliere'",
                    "UPDATE Wines SET Stock = 28 WHERE WineName = 'Kardos'",
                    "UPDATE Wines SET Stock = 20 WHERE WineName = 'Chateau Miraval Rose'",
                    "UPDATE Wines SET Stock = 7 WHERE WineName = 'Andre Clouet Dream Vintage'",
                    "UPDATE Wines SET Stock = 6 WHERE WineName = 'Antinori Tiganello'",
                    "UPDATE Wines SET Stock = 33 WHERE WineName = 'Solo Quinta Roze'"
                };

                foreach (var query in updateQueries)
                {
                    await _database.ExecuteAsync(query);
                }

                Console.WriteLine("All stock values updated successfully!");

                
                var wines = await _database.Table<Wine>().ToListAsync();
                foreach (var wine in wines)
                {
                    Console.WriteLine($"{wine.WineName}: {wine.Stock} in stock");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating stock: {ex.Message}");
            }
        }

        public async Task CreateDefaultAdminAsync()
        {
            try
            {
                
                var adminCount = await GetAdminCountByRoleAsync("Admin");
                if (adminCount == 0)
                {
                    
                    var salt = GenerateSalt();
                    var passwordHash = HashPassword("admin123", salt); 

                    var adminUser = new User
                    {
                        Username = "admin",
                        Email = "admin@vinisplec.com",
                        PasswordHash = passwordHash,
                        Salt = salt,
                        Role = "Admin",
                        CreatedAt = DateTime.UtcNow
                    };

                    await _database.InsertAsync(adminUser);
                    Console.WriteLine("Default admin user created: admin/admin123");
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error creating default admin: {ex.Message}");
            }
        }


        public async Task UpdateWineStockByNameAsync()
        {
            try
            {
               
                var stockMapping = new Dictionary<string, int>
                {      
                    { "Constantin Premium Red Blend", 15 },
                    { "Carassia Blanc de Blancs", 22 },
                    { "COLLET - Espirit Couture", 8 },
                    { "Bacanta Special Edition - Traminer Roz 2022", 30 },
                    { "Premier Cru Fourchaume", 18 },
                    { "Amarone Della Valpolicella Pietro Dal Cero", 12 },
                    { "FN14", 25 },
                    { "Domaine Ceptura Rose", 35 },
                    { "A. Gere MERLOT 2015", 10 },
                    { "Arpad-hegy Pince", 40 },
                    { "Chateau La Gaffeliere", 6 },
                    { "Kardos", 28 },
                    { "Chateau Miraval Rose", 20 },
                    { "Andre Clouet Dream Vintage", 14 },
                    { "Antinori Tiganello", 8 },
                    { "Solo Quinta Roze", 32 }
                };

                var winesUpdated = 0;
                foreach (var mapping in stockMapping)
                {
                    var rowsAffected = await _database.ExecuteAsync(
                        "UPDATE Wines SET Stock = ? WHERE WineName = ?",
                        mapping.Value, mapping.Key);
                    winesUpdated += rowsAffected;
                }

                Console.WriteLine($"Updated stock for {winesUpdated} wines based on name mapping.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating wine stock by name: {ex.Message}");
            }
        }

        //User Operations
        public Task<List<User>> GetUserAsync()
        {
            return _database.Table<User>().ToListAsync();
        }

        public Task<User> GetUserAsync(string username)
        {
            return _database.Table<User>()
                .Where(u => u.Username == username)
                .FirstOrDefaultAsync();
        }

        public Task<User> GetUserByEmailAsync(string email)
        {
            return _database.Table<User>()
                .Where(u => u.Email == email)
                .FirstOrDefaultAsync();
        }

        public Task<User> GetUserByIdAsync(int id)
        {
            return _database.Table<User>()
                .Where(u => u.UserID == id)
                .FirstOrDefaultAsync();
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            return await _database.Table<User>().Where(u => u.Username == username).FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            var result = await _database.UpdateAsync(user);
            return result > 0;
        }

        public async Task<bool> DeleteUserAsync(User user)
        {
            var result = await _database.DeleteAsync(user);
            return result > 0;
        }

        public async Task<List<User>> GetUsersByRoleAsync(string role)
        {
            return await _database.Table<User>().Where(u => u.Role == role).ToListAsync();
        }

        public async Task<int> GetUserCountAsync()
        {
            return await _database.Table<User>().CountAsync();
        }

        public async Task<int> GetAdminCountByRoleAsync(string role)
        {
            return await _database.Table<User>().Where(u => u.Role == role).CountAsync();
        }

        public async Task<bool> RegisterUserAsync(string username, string email, string password, string role = "User")
        {
            
            var existingUser = await GetUserAsync(username);
            if (existingUser != null)
                return false;
            
            var salt = GenerateSalt();
            
            var passwordHash = HashPassword(password, salt);
            
            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = passwordHash,
                Salt = salt,
                Role = role,
                CreatedAt = DateTime.UtcNow
            };
           
            await _database.InsertAsync(user);
            return true;
        }

        public async Task<User> AuthenticateUserAsync(string username, string password)
        {
            var user = await GetUserAsync(username);
            if (user == null)
                return null;

            var passwordHash = HashPassword(password, user.Salt);
           
            if (passwordHash == user.PasswordHash)
                return user;

            return null;
        }


        private string GenerateSalt()
        {
            byte[] saltBytes = new byte[16];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }

        private string HashPassword(string password, string salt)
        {
            using (var sha256 = SHA256.Create())
            {
                var saltedPassword = string.Concat(password, salt);
                var saltedPasswordBytes = Encoding.UTF8.GetBytes(saltedPassword);
                var hashedBytes = sha256.ComputeHash(saltedPasswordBytes);
                return Convert.ToBase64String(hashedBytes);
            }
        }

        public async Task<List<WineShops>> GetWineShopsAsync()
        {
            return await _database.Table<WineShops>().ToListAsync();   
        }
        public async Task<WineShops> GetWineShopsAsync(int id)
        {
            return await _database.Table<WineShops>().Where(i=> i.WineShopID == id).FirstOrDefaultAsync();
        }
        public async Task<int> SaveWineShopAsync(WineShops wineShop)
        {
            if(wineShop.WineShopID != 0)
            {
                return await _database.UpdateAsync(wineShop);
            }
            else
                return await _database.InsertAsync(wineShop);
        }
        
        public async Task<List<Wine>> GetWineAsync()
        {
            return await _database.Table<Wine>().ToListAsync();
        }

        public async Task<List<Wine>> GetWinesWithShopsAsync()
        {
            var wines = await _database.Table<Wine>().ToListAsync();
            var shops = await _database.Table<WineShops>().ToListAsync();

            foreach(var wine in wines)
            {
                wine.Shop = shops.FirstOrDefault(s => s.WineShopID == wine.ShopId);

            }

            return wines;
        }


        public async Task<int> UpdateWineAsync(Wine wine)
        {
            try
            {
                if (wine == null)
                    throw new ArgumentNullException(nameof(wine));

                if (wine.WineID <= 0)
                    throw new ArgumentException("Wine must have a valid Id for update", nameof(wine));

               
                var existingWine = await _database.Table<Wine>().Where(w => w.WineID == wine.WineID).FirstOrDefaultAsync();
                if (existingWine == null)
                {
                    System.Diagnostics.Debug.WriteLine($"Wine with ID {wine.WineID} does not exist in the database.");
                    return 0;
                }

                
                existingWine.WineName = wine.WineName;
                existingWine.WineBrand = wine.WineBrand;
                existingWine.WineColor = wine.WineColor;
                existingWine.WineType = wine.WineType;
                existingWine.WinePrice = wine.WinePrice;

                var rowsAffected = await _database.UpdateAsync(existingWine);

                System.Diagnostics.Debug.WriteLine($"Updated wine: {wine.WineName} (ID: {wine.WineID}), Rows affected: {rowsAffected}");

                return rowsAffected;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating wine: {ex.Message}");
                throw new InvalidOperationException($"Failed to update wine: {ex.Message}", ex);
            }
        }
        public async Task<int> SaveWineAsync(Wine wine)
        {
            if (wine.WineID != 0)
                return await _database.UpdateAsync(wine);
            else
                return await _database.InsertAsync(wine);
        }

        

        public async Task InsertSampleDataAsync()
        {
           
            var existingShops = await _database.Table<WineShops>().CountAsync();
            if (existingShops > 0)
            {
                await UpdateWineStockByNameAsync();
                return;
            }

            var shops = new List<WineShops>
            {
                new WineShops
                {
                    WineShopName = "Casa Cu Vinuri",
                    WineShopAddress = "Calea Martirilor 1989 61, Timișoara 300777, România" ,
                    Latitude = 45.723966 ,
                    Longitude = 21.236925 ,
                    PhoneNumber = "0356208198" ,
                    Email = "contact@casa-cu-vinuri.ro"


                },
                new WineShops
                {
                    WineShopName = "Bibliotheka" ,
                    WineShopAddress = "Strada Eugeniu de Savoya 24, Timișoara 300181, România" ,
                    Latitude = 45.756986,
                    Longitude = 21.226151,
                    PhoneNumber = "0256200555",
                    Email = "office@bibliotheka.ro"



                },
                new WineShops
                {
                    WineShopName = "Enoteca de Savoya",
                    WineShopAddress = "Strada Eugeniu de Savoya 11, Timișoara 300085, România",
                    Latitude = 45.756729,
                    Longitude = 21.228436,
                    PhoneNumber = "0724544423",
                    Email = "office@enotecadesavoya.ro"



                },
                new WineShops
                {
                    WineShopName = "Vinto Shop" ,
                    WineShopAddress ="Str. Mareșal Constantin Prezan 23, Timișoara 307221, România" ,
                    Latitude = 45.7316342,
                    Longitude = 21.2374527,
                    PhoneNumber = "0755080028",
                    Email = "office@vintoshop.ro"

                }
            };
            foreach( var shop in shops)
            {
                await _database.InsertAsync(shop);
            }
            var wines = new List<Wine>
            {
                new Wine {WineName = "Constantin Premium Red Blend", WineBrand = "Crama Garboiu", WineColor= "rosu" , WineType= "sec", WinePrice = 475.50 , ShopId = 1 },
                new Wine {WineName = "Carassia Blanc de Blancs", WineBrand = " Crama Carastelec" , WineColor= "alb" , WineType= "brut" , WinePrice = 325.50,  ShopId = 1 },
                new Wine {WineName = "COLLET - Espirit Couture ", WineBrand = "Collet", WineColor= "alb" , WineType= "brut" , WinePrice = 685.50 , ShopId = 1 },
                new Wine {WineName = "Bacanta Special Edition - Traminer Roz 2022 ", WineBrand = "Crama Girboiu" , WineColor= "roze" , WineType= "sec" , WinePrice = 63.00 , ShopId = 1 },
                new Wine {WineName = "Premier Cru Fourchaume", WineBrand = "Crama Chablis" , WineColor= "alb" , WineType = "demisec" , WinePrice = 159.00,  ShopId = 2 },
                new Wine {WineName = "Amarone Della Valpolicella Pietro Dal Cero ", WineBrand = "Ca Dei Frati" , WineColor= "rosu" , WineType= "demisec" , WinePrice = 475.00 , ShopId = 2 },
                new Wine {WineName = "FN14", WineBrand =  "Crama 1000 de Chipuri", WineColor= "rosu" , WineType= "dulce" , WinePrice = 230.00 , ShopId = 2 },
                new Wine {WineName = "Domaine Ceptura Rose", WineBrand = "Crama Davino" , WineColor="roze" , WineType="dulce" , WinePrice = 95.00, ShopId = 2 },
                new Wine {WineName = "A. Gere MERLOT 2015", WineBrand = "Gere Attila Pinceszete" , WineColor= "rosu" , WineType= "sec" , WinePrice = 510.00 , ShopId = 3 },
                new Wine {WineName = "Arpad-hegy Pince", WineBrand = "Arpad-hegy Pince", WineColor="alb" , WineType="dulce" , WinePrice = 69.00 , ShopId = 3 },
                new Wine {WineName = "Chateau La Gaffeliere", WineBrand = "Chateau La Gaffeliere" , WineColor= "rosu" , WineType= "sec" , WinePrice = 750.00, ShopId = 3 },
                new Wine {WineName = "Kardos", WineBrand = "Crama Kardos" , WineColor= "alb", WineType= "dulce", WinePrice = 99.00 , ShopId = 3 },
                new Wine {WineName = "Chateau Miraval Rose" , WineBrand = "Miraval" , WineColor= "roze" , WineType= "sec" , WinePrice = 130.00 , ShopId = 4 },
                new Wine {WineName = "Andre Clouet Dream Vintage" , WineBrand = "Andre Coulet" , WineColor="alb" , WineType="brut" , WinePrice = 465.00 , ShopId = 4 },
                new Wine {WineName = "Antinori Tiganello", WineBrand = "Antinori" , WineColor= "rosu" , WineType="sec" , WinePrice =600.00 , ShopId = 4 },
                new Wine {WineName = "Solo Quinta Roze" , WineBrand ="Cramele Recas" , WineColor="roze" , WineType="sec" , WinePrice =110.00 , ShopId = 4 },
            };
            foreach(var wine in wines)
            {
                await _database.InsertAsync(wine);
            }
        }
        public async Task<List<WineShops>> GetAllWineShopsAsync()
        {
            return await _database.Table<WineShops>().ToListAsync();
        }

        public async Task<List<Wine>> GetAllWinesAsync()
        {
            return await _database.Table<Wine>().ToListAsync();
        }

        public async Task<WineShops> GetWineShopByIdAsync(int id)
        {
            return await _database.Table<WineShops>()
                                   .Where(w => w.WineShopID == id)
                                   .FirstOrDefaultAsync();
        }

        public async Task<int> DeleteWineShopAsync(WineShops wineShop)
        {
            return await _database.DeleteAsync(wineShop);
        }

        public async Task<List<WineShops>> SearchWineShopsAsync(string searchTerm)
        {
            return await _database.Table<WineShops>()
                                   .Where(w => w.WineShopName.Contains(searchTerm) ||
                                             w.WineShopAddress.Contains(searchTerm))
                                   .ToListAsync();
        }
    }
}
