using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MySql.Data.EntityFrameworkCore.Extensions;
using Oss.Zakat.Models.Content;
using Oss.Zakat.Models.Entity;
using Oss.Zakat.Models.ViewModels;

namespace Oss.Zakat.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        //protected override void OnModelCreating(ModelBuilder builder)
        //{
        //    base.OnModelCreating(builder);

        //    builder.Entity<IdentityUser>(entity => entity.Property(m => m.Id).HasMaxLength(85));
        //    builder.Entity<IdentityUser>(entity => entity.Property(m => m.NormalizedEmail).HasMaxLength(85));
        //    builder.Entity<IdentityUser>(entity => entity.Property(m => m.NormalizedUserName).HasMaxLength(85));

        //    builder.Entity<IdentityRole>(entity => entity.Property(m => m.Id).HasMaxLength(85));
        //    builder.Entity<IdentityRole>(entity => entity.Property(m => m.NormalizedName).HasMaxLength(85));

        //    builder.Entity<IdentityUserLogin<string>>(entity => entity.Property(m => m.LoginProvider).HasMaxLength(85));
        //    builder.Entity<IdentityUserLogin<string>>(entity => entity.Property(m => m.ProviderKey).HasMaxLength(85));
        //    builder.Entity<IdentityUserLogin<string>>(entity => entity.Property(m => m.UserId).HasMaxLength(85));
        //    builder.Entity<IdentityUserRole<string>>(entity => entity.Property(m => m.UserId).HasMaxLength(85));

        //    builder.Entity<IdentityUserRole<string>>(entity => entity.Property(m => m.RoleId).HasMaxLength(85));

        //    builder.Entity<IdentityUserToken<string>>(entity => entity.Property(m => m.UserId).HasMaxLength(85));
        //    builder.Entity<IdentityUserToken<string>>(entity => entity.Property(m => m.LoginProvider).HasMaxLength(85));
        //    builder.Entity<IdentityUserToken<string>>(entity => entity.Property(m => m.Name).HasMaxLength(85));

        //    builder.Entity<IdentityUserClaim<string>>(entity => entity.Property(m => m.Id).HasMaxLength(85));
        //    builder.Entity<IdentityUserClaim<string>>(entity => entity.Property(m => m.UserId).HasMaxLength(85));
        //    builder.Entity<IdentityRoleClaim<string>>(entity => entity.Property(m => m.Id).HasMaxLength(85));
        //    builder.Entity<IdentityRoleClaim<string>>(entity => entity.Property(m => m.RoleId).HasMaxLength(85));

        //}

        //protected override void OnModelCreating(ModelBuilder builder)
        //{
        //    base.OnModelCreating(builder);
        //    builder.HasDefaultSchema("Auth");
        //}


        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    if (modelBuilder == null)
        //    {
        //        throw new ArgumentNullException("modelBuilder");
        //    }

        //    base.OnModelCreating(modelBuilder);

        //    //Shorten key length for Identity



        //    modelBuilder.Entity<IdentityUser>(entity =>
        //   {
        //       entity.Property(m => m.Id).HasMaxLength(128);
        //       entity.Property(m => m.Email).HasMaxLength(128);
        //       entity.Property(m => m.NormalizedEmail).HasMaxLength(128);
        //       entity.Property(m => m.NormalizedUserName).HasMaxLength(128);
        //       entity.Property(m => m.UserName).HasMaxLength(128);
        //   });
        //    modelBuilder.Entity<IdentityRole>(entity =>
        //   {
        //       entity.Property(m => m.Name).HasMaxLength(128);
        //       entity.Property(m => m.NormalizedName).HasMaxLength(128);
        //       entity.Property(m => m.Id).HasMaxLength(128);
        //   });
        //    modelBuilder.Entity<IdentityUserLogin<string>>(entity =>
        //    {
        //        entity.Property(m => m.LoginProvider).HasMaxLength(128);
        //        entity.Property(m => m.ProviderKey).HasMaxLength(128);
        //    });
        //    modelBuilder.Entity<IdentityUserRole<string>>(entity =>
        //    {
        //        entity.Property(m => m.UserId).HasMaxLength(128);
        //        entity.Property(m => m.RoleId).HasMaxLength(128);
        //    });
        //    modelBuilder.Entity<IdentityUserToken<string>>(entity =>
        //    {
        //        entity.Property(m => m.UserId).HasMaxLength(128);
        //        entity.Property(m => m.LoginProvider).HasMaxLength(128);
        //        entity.Property(m => m.Name).HasMaxLength(128);
        //        entity.Property(m => m.Value).HasMaxLength(128);
        //    });


        //}

        public virtual DbSet<Recepient> Recepient { get; set; }
        public virtual DbSet<Payment> Payment { get; set; }
        public virtual DbSet<PaymentRecipients> PaymentRecipients { get; set; }
        public virtual DbSet<Disburse> Disburse { get; set; }
        public virtual DbSet<DisbursePaymentMapping> DisbursePaymentMapping { get; set; }
        public DbSet<about_zakat> about_Zakats { get; set; }
        public DbSet<Notice_Info> Notice_Infos { get; set; }
        public DbSet<programs> Programs  { get; set; }
        public DbSet<success_story> success_Stories  { get; set; }
        public DbSet<Hadith_Class> Hadith_Classes  { get; set; }
        public DbSet<About> Abouts  { get; set; }
        public DbSet<Contact> Contact  { get; set; }
        public DbSet<NisabValue> NisabValue { get; set; }
        public DbSet<SSLCommerzValidatorResponse> SSLCommerzValidatorResponse { get; set; }
        //public DbSet<CalculatorVM> CalculatorVM { get; set; }
        //public DbSet<Calculator> Calculators { get; set; }


    }
}
