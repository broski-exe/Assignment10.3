using Assignment10._3.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10._3.Data
{
    public class CarContext: DbContext
    {
        public DbSet<Car> Cars { get; set; } // table for Cars


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source=KRAFT;initial catalog=CCAD22Cars;integrated security=True;encrypt=False;trustservercertificate=True;MultipleActiveResultSets=True");
        }

        //data seeding

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Car>().HasData(
                new Car {VIN = "Q2E4R",Make = "Subaru",Model = "Crosstrek",Price = 25000,Year = 2021 },
                new Car { VIN = "ER5W3", Make = "Ford", Model = "Fiesta", Price = 15000, Year = 2018 },
                new Car { VIN = "U9OR4", Make = "Honda", Model = "Civic", Price = 20000, Year = 2020 },
                new Car { VIN = "P0IC7", Make = "Audi", Model = "R8", Price = 60000, Year = 2025 },
                new Car { VIN = "N832E", Make = "BMW", Model = "M3", Price = 45000, Year = 2023 }

                );
        }

    }

}
