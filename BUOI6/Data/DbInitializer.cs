using BUOI6.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BUOI6.Data
{
    public static class DbInitializer
    {
        private const string DatabaseName = "MID_BIT242338";

        public static void Initialize(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("BookManagementConnection")
                ?? throw new InvalidOperationException("Connection string 'BookManagementConnection' not found.");

            CreateDatabaseIfNotExists(connectionString);
            CreateTablesIfNotExists(connectionString);
            SeedSampleData(connectionString);
        }

        private static void CreateDatabaseIfNotExists(string connectionString)
        {
            var builder = new SqlConnectionStringBuilder(connectionString)
            {
                InitialCatalog = "master"
            };

            using var connection = new SqlConnection(builder.ConnectionString);
            connection.Open();

            using var command = new SqlCommand($@"
                IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'{DatabaseName}')
                BEGIN
                    CREATE DATABASE [{DatabaseName}];
                END", connection);
            command.ExecuteNonQuery();
        }

        private static void CreateTablesIfNotExists(string connectionString)
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();

            var sql = @"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DishCategories_BIT242338')
                BEGIN
                    CREATE TABLE [DishCategories_BIT242338] (
                        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        [Name] NVARCHAR(100) NOT NULL,
                        [Description] NVARCHAR(500) NULL
                    );
                END

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Dishes_BIT242338')
                BEGIN
                    CREATE TABLE [Dishes_BIT242338] (
                        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        [Name] NVARCHAR(150) NOT NULL,
                        [Price] DECIMAL(18,2) NOT NULL,
                        [PreparationTime] INT NOT NULL,
                        [IsAvailable] BIT NOT NULL,
                        [Description] NVARCHAR(1000) NULL,
                        [DishCategoryId] INT NOT NULL,
                        CONSTRAINT [FK_Dishes_BIT242338_DishCategories_BIT242338]
                            FOREIGN KEY ([DishCategoryId]) REFERENCES [DishCategories_BIT242338]([Id])
                    );
                END

                IF NOT EXISTS (
                    SELECT * FROM sys.indexes
                    WHERE name = 'IX_Dishes_BIT242338_Name_DishCategoryId'
                        AND object_id = OBJECT_ID('Dishes_BIT242338'))
                BEGIN
                    CREATE UNIQUE INDEX [IX_Dishes_BIT242338_Name_DishCategoryId]
                    ON [Dishes_BIT242338] ([Name], [DishCategoryId]);
                END

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DishImages_BIT242338')
                BEGIN
                    CREATE TABLE [DishImages_BIT242338] (
                        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        [ImageUrl] NVARCHAR(1000) NOT NULL,
                        [IsThumbnail] BIT NOT NULL,
                        [DishId] INT NOT NULL,
                        CONSTRAINT [FK_DishImages_BIT242338_Dishes_BIT242338]
                            FOREIGN KEY ([DishId]) REFERENCES [Dishes_BIT242338]([Id]) ON DELETE CASCADE
                    );
                END";

            using var command = new SqlCommand(sql, connection);
            command.ExecuteNonQuery();
        }

        private static void SeedSampleData(string connectionString)
        {
            var optionsBuilder = new DbContextOptionsBuilder<BookManagementDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            using var context = new BookManagementDbContext(optionsBuilder.Options);

            if (context.DishCategories_BIT242338.Any())
            {
                return;
            }

            var khaiVi = new DishCategory_BIT242338 { Name = "Khai vi", Description = "Mon an nhe truoc bua chinh" };
            var monChinh = new DishCategory_BIT242338 { Name = "Mon chinh", Description = "Mon an no va day du dinh duong" };
            var trangMieng = new DishCategory_BIT242338 { Name = "Trang mieng", Description = "Mon ngot sau bua an" };

            context.DishCategories_BIT242338.AddRange(khaiVi, monChinh, trangMieng);
            context.SaveChanges();

            context.Dishes_BIT242338.AddRange(
                new Dish_BIT242338
                {
                    Name = "Goi cuon tom thit",
                    Price = 45000,
                    PreparationTime = 10,
                    IsAvailable = true,
                    Description = "Goi cuon an kem nuoc cham dau phong.",
                    DishCategoryId = khaiVi.Id,
                    DishImages = new List<DishImage_BIT242338>
                    {
                        new() { ImageUrl = "https://images.unsplash.com/photo-1625938145744-e38051539975?auto=format&fit=crop&w=900&q=80", IsThumbnail = true },
                        new() { ImageUrl = "https://images.unsplash.com/photo-1617196034796-73dfa7b1fd56?auto=format&fit=crop&w=900&q=80" }
                    }
                },
                new Dish_BIT242338
                {
                    Name = "Sup bi do",
                    Price = 39000,
                    PreparationTime = 15,
                    IsAvailable = true,
                    Description = "Sup bi do mem min.",
                    DishCategoryId = khaiVi.Id,
                    DishImages = new List<DishImage_BIT242338>
                    {
                        new() { ImageUrl = "https://images.unsplash.com/photo-1476718406336-bb5a9690ee2a?auto=format&fit=crop&w=900&q=80", IsThumbnail = true }
                    }
                },
                new Dish_BIT242338
                {
                    Name = "Com ga xoi mo",
                    Price = 69000,
                    PreparationTime = 25,
                    IsAvailable = true,
                    Description = "Com ga gion da, an kem dua leo va nuoc mam.",
                    DishCategoryId = monChinh.Id,
                    DishImages = new List<DishImage_BIT242338>
                    {
                        new() { ImageUrl = "https://images.unsplash.com/photo-1604908176997-125f25cc6f3d?auto=format&fit=crop&w=900&q=80", IsThumbnail = true }
                    }
                },
                new Dish_BIT242338
                {
                    Name = "Bo luc lac",
                    Price = 89000,
                    PreparationTime = 30,
                    IsAvailable = false,
                    Description = "Bo ap chao voi khoai tay va rau tron.",
                    DishCategoryId = monChinh.Id,
                    DishImages = new List<DishImage_BIT242338>()
                },
                new Dish_BIT242338
                {
                    Name = "Che khuc bach",
                    Price = 35000,
                    PreparationTime = 12,
                    IsAvailable = true,
                    Description = "Trang mieng mat voi hanh nhan va trai cay.",
                    DishCategoryId = trangMieng.Id,
                    DishImages = new List<DishImage_BIT242338>
                    {
                        new() { ImageUrl = "https://images.unsplash.com/photo-1551024601-bec78aea704b?auto=format&fit=crop&w=900&q=80", IsThumbnail = true }
                    }
                });

            context.SaveChanges();
        }
    }
}
