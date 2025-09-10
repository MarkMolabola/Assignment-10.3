using Assignment_10._3.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10._3.Data
{
    public class CarsContext: DbContext
    {
        public DbSet<Cars> Cars { get; set; }
        public DbSet<Make> Makes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source=MARKSALNWR2;initial catalog=PCAD18Cars;integrated security=True;encrypt=False;trustservercertificate=True;MultipleActiveResultSets=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Make>().HasData(
                new Make { MakeId = 1, Name = "Toyota" },
                new Make { MakeId = 2, Name = "Honda" },
                new Make { MakeId = 3, Name = "Ford" },
                new Make { MakeId = 4, Name = "Chevrolet" }
                );
            modelBuilder.Entity<Cars>().HasData(
                new Cars { CarId = "1", VIN = "1HGBH41JXMN109186", MakeID = 1, Model = "Camry", Price = 24000 },
                new Cars { CarId = "2", VIN = "1HGCM82633", MakeID = 2, Model = "Accord", Price = 26000 }
                );

        }
    }
}
