using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<UserRole> UserRoles { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1,
                               Name = "Electronics",
                               ImagePath = "~/images/categories/electronics.png"
                },
                new Category { Id = 2, Name = "Clothing",
                ImagePath = "~/images/categories/clothing.png"
                },
                new Category { Id = 3, Name = "Books",
                ImagePath = "~/images/categories/books.png"
                }
                );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Price = 50000, CategoryId = 1 },
                new Product { Id = 2, Name = "Smartphone", Price = 20000, CategoryId = 1 },
                new Product { Id = 3, Name = "T-Shirt", Price = 500, CategoryId = 2 },
                new Product { Id = 4, Name = "Jeans", Price = 1500, CategoryId = 2 },
                new Product { Id = 5, Name = "Novel", Price = 300, CategoryId = 3 },
                new Product { Id = 6, Name = "Textbook", Price = 1000, CategoryId = 3 }
                );

            modelBuilder.Entity<User>().HasData(

                new User
                {
                    Id = 1,
                    Name = "Admin",
                    Email = "admin@gmail.com",
                    Password = "admin",
                    Age = 30,
                    DateOfBirth = DateTime.Parse("10/12/1996"),
                    Gender = "Male"
                },
                new User
                {
                    Id = 2,
                    Name = "User",
                    Email = "user@gmail.com",
                    Password = "user",
                    Age = 30,
                    DateOfBirth = DateTime.Parse("10/12/2002"),
                    Gender = "Male"
                },
                new User
                {
                   Id = 3,
                   Name = "Sunny",
                   Email = "sunny@gmail.com",
                   Password = "sunny",
                   Age = 23,
                   DateOfBirth = DateTime.Parse("23/05/2003"),
                   Gender = "Male"
                },
                new User
                {
                    Id = 4,
                    Name = "Sandy",
                    Email = "sandy@gmail.com",
                    Password = "sandy",
                    Age = 25,
                    DateOfBirth = DateTime.Parse("12/12/2000"),
                    Gender = "Male"
                },
                new User
                {
                    Id = 5,
                    Name = "Manager",
                    Email = "manager@gmail.com",
                    Password = "manager",
                    Age = 35,
                    DateOfBirth = DateTime.Parse("11/09/1995"),
                    Gender = "Male"

                }
                 );

            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin" },
                new Role { Id = 2, Name = "User" },
                new Role { Id = 3, Name = "Guest" },
                new Role { Id = 4, Name = "Manager" }

                );

            modelBuilder.Entity<UserRole>().HasData(
                new UserRole { Id = 1, UserId = 1, RoleId = 1 },
                new UserRole { Id = 2, UserId = 2, RoleId = 2 },
                new UserRole { Id = 3, UserId = 3, RoleId = 2 },
                new UserRole { Id = 4, UserId = 4, RoleId = 2 },
                new UserRole { Id = 5, UserId = 5, RoleId = 4 }
                );

            modelBuilder.Entity<Order>().HasData(

               new Order
               {
                   Id = 1,
                   UserId = 2, // user@gmail.com
                   OrderDate = new DateTime(2026, 3, 1),
                   TotalAmount = 50000,
                   Status = "Delivered"
               },

               new Order
               {
                   Id = 2,
                   UserId = 3, // sunny@gmail.com
                   OrderDate = new DateTime(2026, 3, 2),
                   TotalAmount = 20000,
                   Status = "Shipped"
               },

               new Order
               {
                   Id = 3,
                   UserId = 4, // sandy@gmail.com
                   OrderDate = new DateTime(2026, 3, 3),
                   TotalAmount = 1800,
                   Status = "Pending"
               },

               new Order
               {
                   Id = 4,
                   UserId = 2,
                   OrderDate = new DateTime(2026, 3, 4),
                   TotalAmount = 1300,
                   Status = "Cancelled"
               }

            );

            modelBuilder.Entity<OrderItem>().HasData(

               // Order 1 - Laptop
               new OrderItem
               {
                   Id = 1,
                   OrderId = 1,
                   ProductId = 1,
                   Quantity = 1,
                   Price = 50000
               },

                // Order 2 - Smartphone
                new OrderItem
                {
                    Id = 2,
                    OrderId = 2,
                    ProductId = 2,
                    Quantity = 1,
                    Price = 20000
                },

                // Order 3 - T-Shirt + Jeans
                new OrderItem
                {
                    Id = 3,
                    OrderId = 3,
                    ProductId = 3,
                    Quantity = 1,
                    Price = 500
                },
             
                new OrderItem
                {
                    Id = 4,
                    OrderId = 3,
                    ProductId = 4,
                    Quantity = 1,
                    Price = 1500
                },
              
                // Order 4 - Novel + Textbook
                new OrderItem
                {
                    Id = 5,
                    OrderId = 4,
                    ProductId = 5,
                    Quantity = 1,
                    Price = 300
                },
              
                new OrderItem
                {
                    Id = 6,
                    OrderId = 4,
                    ProductId = 6,
                    Quantity = 1,
                    Price = 1000
                }
            );
        }
    }
}
