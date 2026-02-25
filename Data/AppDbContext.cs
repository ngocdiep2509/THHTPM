using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MobileStoreMangement.Models;

namespace MobileStoreMangement.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>(); 
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //brand
        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasIndex(x => x.BrandName).IsUnique(); //BrandName la duy nhat
            entity.Property(x => x.BrandName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Country).HasMaxLength(100);
        });
    }
}