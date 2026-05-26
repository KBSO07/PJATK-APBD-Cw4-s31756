using System;
using WebApplication1.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Infrastructure;

public class DatabaseContext(DbContextOptions opt) : DbContext(opt)
{
    public DbSet<Pc> Pcs { get; set; }
    public DbSet<PcComponent> PcComponents { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ComponentManufacturer>().HasData([
            new ComponentManufacturer
            {
                Id = 1,
                Abbreviation = "INT",
                FullName = "Intel Corporation",
                FoundationDate = new DateOnly(1968, 7, 18)
            },
            new ComponentManufacturer
            {
                Id = 2,
                Abbreviation = "KIN",
                FullName = "Kingston Technology",
                FoundationDate = new DateOnly(1987, 10, 17)
            },
            new ComponentManufacturer
            {
                Id = 3,
                Abbreviation = "SAM",
                FullName = "Samsung Electronics",
                FoundationDate = new DateOnly(1969, 1, 13)
            }
        ]);

        modelBuilder.Entity<ComponentType>().HasData([
            new ComponentType
            {
                Id = 1,
                Abbreviation = "CPU",
                Name = "Processor"
            },
            new ComponentType
            {
                Id = 2,
                Abbreviation = "RAM",
                Name = "Memory"
            },
            new ComponentType
            {
                Id = 3,
                Abbreviation = "SSD",
                Name = "Storage"
            }
        ]);

        modelBuilder.Entity<Component>().HasData([
            new Component
            {
                Code = "CPU0001",
                Name = "Intel Core i7-13700K",
                Description = "16-core desktop processor",
                ComponentManufacturersId = 1,
                ComponentTypesId = 1
            },
            new Component
            {
                Code = "RAM0001",
                Name = "Kingston Fury Beast 32GB",
                Description = "DDR5 RAM kit 32GB",
                ComponentManufacturersId = 2,
                ComponentTypesId = 2
            },
            new Component
            {
                Code = "SSD0001",
                Name = "Samsung 980 PRO 2TB",
                Description = "High-speed NVMe SSD",
                ComponentManufacturersId = 3,
                ComponentTypesId = 3
            }
        ]);

        modelBuilder.Entity<Pc>().HasData([
            new Pc
            {
                Id = 1,
                Name = "Creator Workstation Z",
                Weight = 9.4,
                Warranty = 48,
                CreatedAt = DateTime.Parse("2026-03-10T11:20:00"),
                Stock = 3
            },
            new Pc
            {
                Id = 2,
                Name = "Student Compact S",
                Weight = 3.8,
                Warranty = 24,
                CreatedAt = DateTime.Parse("2026-02-22T08:45:00"),
                Stock = 18
            }
        ]);

        modelBuilder.Entity<PcComponent>().HasData([
            new PcComponent
            {
                PcId = 1,
                ComponentCode = "CPU0001",
                Amount = 1
            },
            new PcComponent
            {
                PcId = 1,
                ComponentCode = "RAM0001",
                Amount = 2
            },
            new PcComponent
            {
                PcId = 2,
                ComponentCode = "SSD0001",
                Amount = 1
            }
        ]);
    }
};    