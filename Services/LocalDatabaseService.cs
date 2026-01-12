using SQLite;
using FocusGarden.Models.Database;
using System.Diagnostics;
using FocusGarden.Services;

namespace FocusGarden.Services;

public class LocalDatabaseService
{
    private SQLiteAsyncConnection? _database;
    private static readonly object _initLock = new object();
    private static bool _isInitializing = false;

    private const string DatabaseFilename = "focusgarden.db3";
    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite |
        SQLiteOpenFlags.Create |
        SQLiteOpenFlags.SharedCache;

    private async Task InitializeAsync()
    {
        // Thread-safe initialization
        if (_database != null)
            return;

        lock (_initLock)
        {
            if (_isInitializing)
            {
                // Wait for initialization to complete
                return;
            }
            _isInitializing = true;
        }

        try
        {
            var databasePath = Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
            FileLogger.LogInfo($"📁 Database path: {databasePath}");

            // Check if directory exists
            var directory = Path.GetDirectoryName(databasePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
                FileLogger.LogInfo($"📁 Created directory: {directory}");
            }

            _database = new SQLiteAsyncConnection(databasePath, Flags);

            // Create tables if they don't exist
            FileLogger.LogInfo("🔨 Creating database tables...");
            await _database.CreateTableAsync<User>();
            await _database.CreateTableAsync<GardenSlotEntity>();

            FileLogger.LogInfo("✅ Database initialized and tables created");
        }
        catch (Exception ex)
        {
            FileLogger.LogError("❌ DATABASE INITIALIZATION ERROR", ex);
            _database = null; // Reset on error
            throw; // Re-throw to be caught by ViewModels
        }
        finally
        {
            lock (_initLock)
            {
                _isInitializing = false;
            }
        }
    }

    private async Task<SQLiteAsyncConnection> GetDatabaseAsync()
    {
        await InitializeAsync();
        return _database!;
    }

    // USER OPERATIONS
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        var db = await GetDatabaseAsync();
        return await db.Table<User>()
            .Where(u => u.Email == email)
            .FirstOrDefaultAsync();
    }

    public async Task<User?> AuthenticateUserAsync(string email, string password)
    {
        try
        {
            var db = await GetDatabaseAsync();
            var user = await db.Table<User>()
                .Where(u => u.Email == email && u.Password == password)
                .FirstOrDefaultAsync();

            if (user != null)
            {
                user.LastLogin = DateTime.Now;
                await db.UpdateAsync(user);
                FileLogger.LogInfo($"✅ User authenticated: {user.Email}");
            }
            else
            {
                FileLogger.LogWarning($"⚠️ Authentication failed: Email '{email}' not found or password incorrect");
            }

            return user;
        }
        catch (Exception ex)
        {
            FileLogger.LogError("❌ AuthenticateUserAsync Error", ex);
            throw;
        }
    }

    public async Task<int> CreateUserAsync(User user)
    {
        try
        {
            var db = await GetDatabaseAsync();
            
            // Check if email already exists
            var existing = await GetUserByEmailAsync(user.Email);
            if (existing != null)
            {
                FileLogger.LogWarning($"❌ User already exists: {user.Email}");
                return -1;
            }

            FileLogger.LogInfo($"🔨 Inserting new user: {user.Email}");
            var result = await db.InsertAsync(user);
            
            if (user.Id <= 0)
            {
                FileLogger.LogWarning($"⚠️ Warning: User ID is {user.Id} after insert. Result: {result}");
                // Try to get the user back to get the auto-incremented ID
                var insertedUser = await GetUserByEmailAsync(user.Email);
                if (insertedUser != null)
                {
                    user.Id = insertedUser.Id;
                }
            }
            
            FileLogger.LogInfo($"✅ User created: {user.Email} (ID: {user.Id})");
            
            // Create 9 empty garden slots for new user
            if (user.Id > 0)
            {
                await InitializeUserGardenAsync(user.Id);
            }
            else
            {
                FileLogger.LogError($"❌ Cannot initialize garden: User ID is invalid ({user.Id})");
                throw new Exception("Failed to create user. User ID is invalid.");
            }
            
            return user.Id;
        }
        catch (SQLiteException sqlEx)
        {
            FileLogger.LogError($"❌ SQLite Error in CreateUserAsync (Code: {sqlEx.Result})", sqlEx);
            throw new Exception($"Database error: {sqlEx.Message}", sqlEx);
        }
        catch (Exception ex)
        {
            FileLogger.LogError("❌ CreateUserAsync Error", ex);
            throw;
        }
    }

    public async Task<int> UpdateUserCoinsAsync(int userId, int newCoinBalance)
    {
        var db = await GetDatabaseAsync();
        var user = await db.Table<User>().Where(u => u.Id == userId).FirstOrDefaultAsync();
        
        if (user != null)
        {
            user.CoinBalance = newCoinBalance;
            await db.UpdateAsync(user);
            FileLogger.LogInfo($"💰 Coins updated for user {userId}: {newCoinBalance}");
            return newCoinBalance;
        }
        
        return 0;
    }

    // GARDEN OPERATIONS
    private async Task InitializeUserGardenAsync(int userId)
    {
        try
        {
            var db = await GetDatabaseAsync();
            
            FileLogger.LogInfo($"🌱 Initializing garden slots for user {userId}...");
            
            for (int i = 0; i < 9; i++)
            {
                var slot = new GardenSlotEntity
                {
                    UserId = userId,
                    SlotIndex = i,
                    IsPlanted = false,
                    PlantStage = 0
                };
                
                await db.InsertAsync(slot);
                FileLogger.LogInfo($"  ✓ Slot {i} created");
            }
            
            FileLogger.LogInfo($"✅ Initialized 9 garden slots for user {userId}");
        }
        catch (Exception ex)
        {
            FileLogger.LogError("❌ InitializeUserGardenAsync Error", ex);
            throw new Exception($"Failed to initialize garden slots: {ex.Message}", ex);
        }
    }

    public async Task<List<GardenSlotEntity>> GetUserGardenSlotsAsync(int userId)
    {
        var db = await GetDatabaseAsync();
        var slots = await db.Table<GardenSlotEntity>()
            .Where(s => s.UserId == userId)
            .OrderBy(s => s.SlotIndex)
            .ToListAsync();

        FileLogger.LogInfo($"📦 Loaded {slots.Count} garden slots for user {userId}");
        return slots;
    }

    public async Task<int> UpdateGardenSlotAsync(GardenSlotEntity slot)
    {
        var db = await GetDatabaseAsync();
        var result = await db.UpdateAsync(slot);
        FileLogger.LogInfo($"💾 Garden slot {slot.SlotIndex} updated (UserId: {slot.UserId})");
        return result;
    }

    public async Task<int> SaveGardenSlotAsync(GardenSlotEntity slot)
    {
        var db = await GetDatabaseAsync();
        
        if (slot.Id > 0)
        {
            return await db.UpdateAsync(slot);
        }
        else
        {
            return await db.InsertAsync(slot);
        }
    }

    public async Task<int> ClearGardenSlotAsync(int userId, int slotIndex)
    {
        var db = await GetDatabaseAsync();
        var slot = await db.Table<GardenSlotEntity>()
            .Where(s => s.UserId == userId && s.SlotIndex == slotIndex)
            .FirstOrDefaultAsync();

        if (slot != null)
        {
            slot.IsPlanted = false;
            slot.PlantStage = 0;
            slot.PlantType = string.Empty;
            slot.PlantIcon = string.Empty;
            return await db.UpdateAsync(slot);
        }

        return 0;
    }

    // UTILITY
    public async Task<int> GetTotalUsersAsync()
    {
        try
        {
            var db = await GetDatabaseAsync();
            return await db.Table<User>().CountAsync();
        }
        catch (Exception ex)
        {
            FileLogger.LogError("❌ GetTotalUsersAsync Error", ex);
            throw;
        }
    }

    // DIAGNOSTICS
    public async Task<string> GetDatabaseInfoAsync()
    {
        try
        {
            var db = await GetDatabaseAsync();
            var userCount = await db.Table<User>().CountAsync();
            var slotCount = await db.Table<GardenSlotEntity>().CountAsync();
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
            
            return $"Database Path: {dbPath}\n" +
                   $"Users: {userCount}\n" +
                   $"Garden Slots: {slotCount}\n" +
                   $"Database Exists: {File.Exists(dbPath)}";
        }
        catch (Exception ex)
        {
            return $"Error getting database info: {ex.Message}";
        }
    }
}
