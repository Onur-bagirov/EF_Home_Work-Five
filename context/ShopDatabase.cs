using EF_Home_Work_Five.Entities;
using Microsoft.EntityFrameworkCore;
namespace EF_Home_Work_Five.context
{
    internal class ShopDatabase : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=WINDOWS_11_ONUR\\MSSQLSERVER01;Initial Catalog=ShopDataBase;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
            base.OnConfiguring(optionsBuilder);
        }
        public DbSet<Shop> Shops { get; set; }
        public DbSet<ShopInfo> ShopInofs { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<StoreSItems> StoreItmes { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Shop>(s =>
            {
                s.ToTable("Shop");
                s.HasKey(k => k.Id);
                s.Property(p => p.Name).HasMaxLength(50).IsRequired();
                s.Property(p => p.ID_ShopInfo).HasMaxLength(50).IsRequired();
                s.HasOne(x => x.ShopInfo).WithOne(y => y.Shop);

                s.HasOne(h => h.ShopInfo).WithOne(o => o.Shop).HasForeignKey<Shop>(g => g.ID_ShopInfo).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ShopInfo>(si =>
            {
                si.ToTable("ShopInfo");
                si.HasKey(h => h.Id);
                si.Property(p => p.Number).IsRequired();
                si.Property(p => p.Email).HasMaxLength(50).IsRequired();
                si.Property(p => p.Location).HasMaxLength(50).IsRequired();
            });

            modelBuilder.Entity<Store>(sr =>
            {
                sr.ToTable("Store");
                sr.HasKey(h => h.Id);
                sr.Property(p => p.Name).HasMaxLength(50).IsRequired();

                sr.HasMany(x => x.StoreItems).WithOne(x => x.Store).HasForeignKey(f => f.ID_Store).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<StoreSItems>(st =>
            {
                st.ToTable("StoreSItems");
                st.HasKey(h => h.Id);
                st.Property(p => p.Name).HasMaxLength(100).IsRequired();
                st.Property(p => p.Price).IsRequired();
            });
        }
    }
}
