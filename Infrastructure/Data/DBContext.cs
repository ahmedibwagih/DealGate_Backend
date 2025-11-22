

using Core.Entities;
using Core.DTOs;
using Core.Entities;
using Core.Other;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Bcpg;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Metrics;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Core.Entities;


namespace Infrastructure.Data
{





    public partial class DBContext :DbContext//: DynamoContext
    {

        public DBContext(DbContextOptions<DBContext> options
               
        ) : base(options)
        {
            
        }


        public virtual DbSet<Customers> Customers { get; set; }

        public virtual DbSet<DeliveryTimes> DeliveryTimes { get; set; }

        public virtual DbSet<OfferProducts> OfferProducts { get; set; }

        public virtual DbSet<OfferRegions> OfferRegions { get; set; }

        public virtual DbSet<Offers> Offers { get; set; }

        public virtual DbSet<OrderItems> OrderItems { get; set; }

        public virtual DbSet<Orders> Orders { get; set; }

        public virtual DbSet<Products> Products { get; set; }

        public virtual DbSet<Regions> Regions { get; set; }

        // public virtual DbSet<WfUsers> WfUsers { get; set; }



        public DBContext() : base()
        { }
            //this.session = session;
            //this.userConfiguration = userConfiguration;
            //this.roleConfiguration = roleConfiguration;
            //this.userRolesConfiguration = userRolesConfiguration;
            ////temperory solution to prevent deleted users, should be move to DynamoAuthorize or AppAuthorize
            //if (this.session.UserId != null)
            //{
            //    var user = this.Users.Find(this.session.UserId);
            //    if (user == null)
            //    {
            //        throw new DynamoException("User not existed!");
            //    }
            //}
       


        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customers>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Customer__3214EC27258C65B3");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.Address).HasMaxLength(500);
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200);
                entity.Property(e => e.Phone)
                    .IsRequired()
                    .HasMaxLength(20);
                entity.Property(e => e.RegionId).HasColumnName("RegionID");

                entity.HasOne(d => d.Region).WithMany(p => p.Customers)
                    .HasForeignKey(d => d.RegionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Customers__Regio__44FF419A");
            });

            modelBuilder.Entity<DeliveryTimes>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Delivery__3214EC2702ECF744");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.TimeLabel)
                    .IsRequired()
                    .HasMaxLength(200);
            });

            modelBuilder.Entity<OfferProducts>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__OfferPro__3214EC278D5BA98E");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.OfferId).HasColumnName("OfferID");
                entity.Property(e => e.ProductId).HasColumnName("ProductID");
                entity.Property(e => e.Quantity).HasDefaultValue(1);

                entity.HasOne(d => d.Offer).WithMany(p => p.OfferProducts)
                    .HasForeignKey(d => d.OfferId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__OfferProd__Offer__4E88ABD4");

                entity.HasOne(d => d.Product).WithMany(p => p.OfferProducts)
                    .HasForeignKey(d => d.ProductId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__OfferProd__Produ__4F7CD00D");
            });

            modelBuilder.Entity<OfferRegions>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__OfferReg__3214EC27345D3AE3");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.IsAvailable).HasDefaultValue(true);
                entity.Property(e => e.OfferId).HasColumnName("OfferID");
                entity.Property(e => e.PriceForRegion).HasColumnType("decimal(10, 2)");
                entity.Property(e => e.RegionId).HasColumnName("RegionID");

                entity.HasOne(d => d.Offer).WithMany(p => p.OfferRegions)
                    .HasForeignKey(d => d.OfferId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__OfferRegi__Offer__534D60F1");

                entity.HasOne(d => d.Region).WithMany(p => p.OfferRegions)
                    .HasForeignKey(d => d.RegionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__OfferRegi__Regio__5441852A");
            });

            modelBuilder.Entity<Offers>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Offers__3214EC275006150D");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.BasePrice).HasColumnType("decimal(10, 2)");
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.OfferName)
                    .IsRequired()
                    .HasMaxLength(200);
            });

            modelBuilder.Entity<OrderItems>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__OrderIte__3214EC27C7663036");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.OfferId).HasColumnName("OfferID");
                entity.Property(e => e.OrderId).HasColumnName("OrderID");
                entity.Property(e => e.PriceAtOrder).HasColumnType("decimal(10, 2)");
                entity.Property(e => e.Quantity).HasDefaultValue(1);

                entity.HasOne(d => d.Offer).WithMany(p => p.OrderItems)
                    .HasForeignKey(d => d.OfferId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__OrderItem__Offer__59063A47");

                entity.HasOne(d => d.Order).WithMany(p => p.OrderItems)
                    .HasForeignKey(d => d.OrderId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__OrderItem__Order__5812160E");
            });

            modelBuilder.Entity<Orders>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Orders__3214EC2776FF0584");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
                entity.Property(e => e.DeliveryTimeId).HasColumnName("DeliveryTimeID");
                entity.Property(e => e.OrderDate)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.Status)
                    .HasMaxLength(50)
                    .HasDefaultValue("Pending");
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(10, 2)");

                entity.HasOne(d => d.Customer).WithMany(p => p.Orders)
                    .HasForeignKey(d => d.CustomerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Orders__Customer__49C3F6B7");

                entity.HasOne(d => d.DeliveryTime).WithMany(p => p.Orders)
                    .HasForeignKey(d => d.DeliveryTimeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Orders__Delivery__4AB81AF0");
            });

            modelBuilder.Entity<Products>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Products__3214EC27A5024498");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.ProductName)
                    .IsRequired()
                    .HasMaxLength(200);
                entity.Property(e => e.PurchasePrice).HasColumnType("decimal(10, 2)");
                entity.Property(e => e.SalePrice).HasColumnType("decimal(10, 2)");
            });

            modelBuilder.Entity<Regions>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Regions__3214EC27E5D9C515");

                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.RegionName)
                    .IsRequired()
                    .HasMaxLength(200);
            });

            OnModelCreatingPartial(modelBuilder);
        }


        //protected override void OnModelCreating(ModelBuilder builder)
        //{

        //    base.OnModelCreating(builder);
        //    ApplyConfigurations(builder);
        //    SetProductMapping(builder);
        //    SetAttachmentMapping(builder);

        //    //builder.Entity<WfUsers>(entity =>
        //    //{
        //    //    //entity.Property(u => u.UserId).ValueGeneratedOnAdd();
        //    //    entity.HasKey(e => e.UserId);


        //    //});

        //}


        private void SetProductMapping(ModelBuilder builder)
        {
            //builder.Entity<ProductAddition>()
            //.HasOne(bc => bc.Product)
            //.WithMany(c => c.ProductAdditions)
            //.HasForeignKey(bc => bc.ProductId);


         
        }

        private void SetAttachmentMapping(ModelBuilder builder)
        {
          
        }

        //protected override void ApplyGlobalFilters(ModelBuilder builder)
        //{
        //    //base.ApplyGlobalFilters(builder);
        //    //builder.SetQueryFilterByInterfce<ISoftDelete>(p => !p.IsDeleted);
        //}

        //protected override void EntityAdding(object entity)
        //{
     
        //}

        private void ApplyConfigurations(ModelBuilder builder)
        {
            //builder.ApplyConfiguration(userConfiguration);
            //builder.ApplyConfiguration(roleConfiguration);
            //builder.ApplyConfiguration(userRolesConfiguration);
        }

        public async Task fill_Privilage()
        {
            try
            {
                using (var connection = Database.GetDbConnection())
                {
                    // Open the connection if it's closed
                    if (connection.State != System.Data.ConnectionState.Open)
                        await connection.OpenAsync();
                    using (var command = connection.CreateCommand())
                    {
                        Thread.SpinWait(2000);
                        command.CommandText = "EXEC fill_Privilage ";

                        // Execute the query and return the result
                        await command.ExecuteNonQueryAsync();
                    }

                    //await Database.ExecuteSqlRawAsync("EXEC fill_Privilage ");

                }
            }
            catch (Exception ex)
            {
               await  Database.RollbackTransactionAsync();
                using (var connection = Database.GetDbConnection())
                {
                    // Open the connection if it's closed
                    if (connection.State != System.Data.ConnectionState.Open)
                        await connection.OpenAsync();
                    using (var command = connection.CreateCommand())
                    {
                        Thread.SpinWait(2000);
                        command.CommandText = "EXEC fill_Privilage ";

                        // Execute the query and return the result
                        await command.ExecuteNonQueryAsync();
                    }

                    //await Database.ExecuteSqlRawAsync("EXEC fill_Privilage ");

                }
            }

          //  await Database.ExecuteSqlRawAsync("EXEC fill_Privilage ");
        }

    }
}
