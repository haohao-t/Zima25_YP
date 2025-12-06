using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Models
{
    public partial class AppDbContext : DbContext
    {
        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Addresses> Addresses { get; set; }
        public virtual DbSet<CarModels> CarModels { get; set; }
        public virtual DbSet<Colors> Colors { get; set; }
        public virtual DbSet<Companies> Companies { get; set; }
        public virtual DbSet<Drivers> Drivers { get; set; }
        public virtual DbSet<DriversAdresses> DriversAdresses { get; set; }
        public virtual DbSet<Employment> Employment { get; set; }
        public virtual DbSet<EngineTypes> EngineTypes { get; set; }
        public virtual DbSet<Jobs> Jobs { get; set; }
        public virtual DbSet<LicenceCategories> LicenceCategories { get; set; }
        public virtual DbSet<LicenceStatusHistory> LicenceStatusHistory { get; set; }
        public virtual DbSet<LicenceStatuses> LicenceStatuses { get; set; }
        public virtual DbSet<Licences> Licences { get; set; }
        public virtual DbSet<LicencesAndCategories> LicencesAndCategories { get; set; }
        public virtual DbSet<Manufacturer> Manufacturer { get; set; }
        public virtual DbSet<RegionAdditionalCodes> RegionAdditionalCodes { get; set; }
        public virtual DbSet<Regions> Regions { get; set; }
        public virtual DbSet<TypeOfDrive> TypeOfDrive { get; set; }
        public virtual DbSet<Vehicles> Vehicles { get; set; }
        public virtual DbSet<VehiclesAndLicences> VehiclesAndLicences { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
                optionsBuilder.UseSqlServer("Server=LAPTOP-G6D0M69E;Database=Session1;Trusted_Connection=True;TrustServerCertificate=True");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Addresses>(entity =>
            {
                entity.HasKey(e => e.AddressId)
                    .HasName("PK__Addresse__CAA247C802AA1B10");

                entity.Property(e => e.AddressId).HasColumnName("address_id");

                entity.Property(e => e.AddressLine)
                    .IsRequired()
                    .HasColumnName("address_line")
                    .HasMaxLength(255);

                entity.Property(e => e.Postcode)
                    .IsRequired()
                    .HasColumnName("postcode")
                    .HasMaxLength(10)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CarModels>(entity =>
            {
                entity.HasKey(e => e.ModelId)
                    .HasName("PK__Car_mode__DC39CAF4B9E6E86D");

                entity.ToTable("Car_models");

                entity.Property(e => e.ModelId)
                    .HasColumnName("model_id")
                    .ValueGeneratedNever();

                entity.Property(e => e.ManufacturerId).HasColumnName("manufacturer_id");

                entity.Property(e => e.ModelName)
                    .IsRequired()
                    .HasColumnName("model_name")
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.Manufacturer)
                    .WithMany(p => p.CarModels)
                    .HasForeignKey(d => d.ManufacturerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Car_model__manuf__619B8048");
            });

            modelBuilder.Entity<Colors>(entity =>
            {
                entity.HasKey(e => e.ColorNum)
                    .HasName("PK__Colors__223AE68B8FD36324");

                entity.HasIndex(e => e.ColorCode)
                    .HasName("UQ__Colors__36FA9582A22AFDA1")
                    .IsUnique();

                entity.Property(e => e.ColorNum)
                    .HasColumnName("color_num")
                    .ValueGeneratedNever();

                entity.Property(e => e.ColorCode)
                    .IsRequired()
                    .HasColumnName("color_code")
                    .HasMaxLength(7);

                entity.Property(e => e.ColorNameEn)
                    .IsRequired()
                    .HasColumnName("color_name_en")
                    .HasMaxLength(35);

                entity.Property(e => e.ColorNameRu)
                    .IsRequired()
                    .HasColumnName("color_name_ru")
                    .HasMaxLength(35);

                entity.Property(e => e.IsMettalic).HasColumnName("is_mettalic");

                entity.Property(e => e.NameEn)
                    .IsRequired()
                    .HasColumnName("name_en")
                    .HasMaxLength(35);

                entity.Property(e => e.NameRu)
                    .IsRequired()
                    .HasColumnName("name_ru")
                    .HasMaxLength(35);
            });

            modelBuilder.Entity<Companies>(entity =>
            {
                entity.HasKey(e => e.CompanyId)
                    .HasName("PK__Companie__3E26723521F11C9E");

                entity.Property(e => e.CompanyId).HasColumnName("company_id");

                entity.Property(e => e.CompanyName)
                    .IsRequired()
                    .HasColumnName("company_name")
                    .HasMaxLength(60);
            });

            modelBuilder.Entity<Drivers>(entity =>
            {
                entity.HasKey(e => e.DriverId)
                    .HasName("PK__Drivers__A411C5BD0054FC2F");

                entity.HasIndex(e => e.PassportNumber)
                    .HasName("UQ__Drivers__D2CA62993DF8ECA6")
                    .IsUnique();

                entity.HasIndex(e => e.PassportSerial)
                    .HasName("UQ__Drivers__070654C2ED6CE844")
                    .IsUnique();

                entity.Property(e => e.DriverId).HasColumnName("driver_id");

                entity.Property(e => e.DriverDescription)
                    .HasColumnName("driver_description")
                    .HasMaxLength(250);

                entity.Property(e => e.DriverLastname)
                    .IsRequired()
                    .HasColumnName("driver_lastname")
                    .HasMaxLength(50);

                entity.Property(e => e.DriverMiddlename)
                    .IsRequired()
                    .HasColumnName("driver_middlename")
                    .HasMaxLength(50);

                entity.Property(e => e.DriverName)
                    .IsRequired()
                    .HasColumnName("driver_name")
                    .HasMaxLength(50);

                entity.Property(e => e.Email)
                    .HasColumnName("email")
                    .HasMaxLength(50);

                entity.Property(e => e.PassportNumber)
                    .IsRequired()
                    .HasColumnName("passport_number")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.PassportSerial)
                    .IsRequired()
                    .HasColumnName("passport_serial")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Phone)
                    .IsRequired()
                    .HasColumnName("phone")
                    .HasMaxLength(20);

                entity.Property(e => e.Photo)
                    .HasColumnName("photo")
                    .HasMaxLength(30);
            });

            modelBuilder.Entity<DriversAdresses>(entity =>
            {
                entity.HasKey(e => new { e.DriverId, e.AddressId })
                    .HasName("PK__Drivers___38BBE1C125FE8814");

                entity.ToTable("Drivers_adresses");

                entity.Property(e => e.DriverId).HasColumnName("driver_id");

                entity.Property(e => e.AddressId).HasColumnName("address_id");

                entity.Property(e => e.AddressLifeId).HasColumnName("address_life_id");

                entity.HasOne(d => d.Address)
                    .WithMany(p => p.DriversAdressesAddress)
                    .HasForeignKey(d => d.AddressId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Drivers_a__addre__628FA481");

                entity.HasOne(d => d.AddressLife)
                    .WithMany(p => p.DriversAdressesAddressLife)
                    .HasForeignKey(d => d.AddressLifeId)
                    .HasConstraintName("FK__Drivers_a__addre__6383C8BA");

                entity.HasOne(d => d.Driver)
                    .WithMany(p => p.DriversAdresses)
                    .HasForeignKey(d => d.DriverId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Drivers_a__drive__6477ECF3");
            });

            modelBuilder.Entity<Employment>(entity =>
            {
                entity.Property(e => e.EmploymentId).HasColumnName("employment_id");

                entity.Property(e => e.CompanyId).HasColumnName("company_id");

                entity.Property(e => e.DriverId).HasColumnName("driver_id");

                entity.Property(e => e.JobId).HasColumnName("job_id");

                entity.HasOne(d => d.Company)
                    .WithMany(p => p.Employment)
                    .HasForeignKey(d => d.CompanyId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Employmen__compa__656C112C");

                entity.HasOne(d => d.Driver)
                    .WithMany(p => p.Employment)
                    .HasForeignKey(d => d.DriverId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Employmen__drive__66603565");

                entity.HasOne(d => d.Job)
                    .WithMany(p => p.Employment)
                    .HasForeignKey(d => d.JobId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Employmen__job_i__6754599E");
            });

            modelBuilder.Entity<EngineTypes>(entity =>
            {
                entity.HasKey(e => e.EngineId)
                    .HasName("PK__Engine_t__7059A59F548686DB");

                entity.ToTable("Engine_types");

                entity.Property(e => e.EngineId)
                    .HasColumnName("engine_id")
                    .ValueGeneratedNever();

                entity.Property(e => e.NameEn)
                    .IsRequired()
                    .HasColumnName("name_en")
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.NameRu)
                    .IsRequired()
                    .HasColumnName("name_ru")
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Jobs>(entity =>
            {
                entity.HasKey(e => e.JobId)
                    .HasName("PK__Jobs__6E32B6A5129BD06C");

                entity.Property(e => e.JobId).HasColumnName("job_id");

                entity.Property(e => e.JobName)
                    .IsRequired()
                    .HasColumnName("job_name")
                    .HasMaxLength(60);
            });

            modelBuilder.Entity<LicenceCategories>(entity =>
            {
                entity.HasKey(e => e.CategoryId)
                    .HasName("PK__Licence___D54EE9B41F02025E");

                entity.ToTable("Licence_categories");

                entity.HasIndex(e => e.CategoryCode)
                    .HasName("UQ__Licence___BC9D1E7CBEC9BE34")
                    .IsUnique();

                entity.Property(e => e.CategoryId)
                    .HasColumnName("category_id")
                    .ValueGeneratedNever();

                entity.Property(e => e.CategoryCode)
                    .IsRequired()
                    .HasColumnName("category_code")
                    .HasMaxLength(3);
            });

            modelBuilder.Entity<LicenceStatusHistory>(entity =>
            {
                entity.ToTable("Licence_status_history");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.ChangeDate)
                    .HasColumnName("change_date")
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.LicenceId).HasColumnName("licence_id");

                entity.Property(e => e.Reason)
                    .HasColumnName("reason")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.StatusId).HasColumnName("status_id");

                entity.HasOne(d => d.Licence)
                    .WithMany(p => p.LicenceStatusHistory)
                    .HasForeignKey(d => d.LicenceId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Licence_s__licen__09A971A2");

                entity.HasOne(d => d.Status)
                    .WithMany(p => p.LicenceStatusHistory)
                    .HasForeignKey(d => d.StatusId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Licence_s__statu__0A9D95DB");
            });

            modelBuilder.Entity<LicenceStatuses>(entity =>
            {
                entity.ToTable("Licence_statuses");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .ValueGeneratedNever();

                entity.Property(e => e.StatusName)
                    .HasColumnName("status_name")
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Licences>(entity =>
            {
                entity.HasKey(e => e.LicenceId)
                    .HasName("PK__Licences__8F6AD82EBD4C027D");

                entity.HasIndex(e => new { e.LicenceSeries, e.LicenceNumber })
                    .HasName("UQ__Licences__F5F8E05677E0F913")
                    .IsUnique();

                entity.Property(e => e.LicenceId)
                    .HasColumnName("licence_id")
                    .ValueGeneratedNever();

                entity.Property(e => e.DriverId).HasColumnName("driver_id");

                entity.Property(e => e.ExpireDate)
                    .HasColumnName("expire_date")
                    .HasColumnType("date");

                entity.Property(e => e.LicenceDate)
                    .HasColumnName("licence_date")
                    .HasColumnType("date");

                entity.Property(e => e.LicenceNumber)
                    .IsRequired()
                    .HasColumnName("licence_number")
                    .HasMaxLength(6);

                entity.Property(e => e.LicenceSeries)
                    .IsRequired()
                    .HasColumnName("licence_series")
                    .HasMaxLength(5);

               

                entity.HasOne(d => d.Driver)
                    .WithMany(p => p.Licences)
                    .HasForeignKey(d => d.DriverId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Licences__driver__68487DD7");
            });

            modelBuilder.Entity<LicencesAndCategories>(entity =>
            {
                entity.HasKey(e => new { e.LicenceId, e.CategoryId })
                    .HasName("PK__Licences__D23E36B5FAA452A0");

                entity.ToTable("Licences_and_categories");

                entity.Property(e => e.LicenceId).HasColumnName("licence_id");

                entity.Property(e => e.CategoryId).HasColumnName("category_id");

                entity.HasOne(d => d.Category)
                    .WithMany(p => p.LicencesAndCategories)
                    .HasForeignKey(d => d.CategoryId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Licences___categ__4CA06362");

                entity.HasOne(d => d.Licence)
                    .WithMany(p => p.LicencesAndCategories)
                    .HasForeignKey(d => d.LicenceId)
                    .HasConstraintName("FK__Licences___licen__4BAC3F29");
            });

            modelBuilder.Entity<Manufacturer>(entity =>
            {
                entity.HasIndex(e => e.ManufacturerName)
                    .HasName("UQ__Manufact__44800B7C8FBE4A4D")
                    .IsUnique();

                entity.Property(e => e.ManufacturerId)
                    .HasColumnName("manufacturer_id")
                    .ValueGeneratedNever();

                entity.Property(e => e.ManufacturerName)
                    .IsRequired()
                    .HasColumnName("manufacturer_name")
                    .HasMaxLength(20);
            });

            modelBuilder.Entity<RegionAdditionalCodes>(entity =>
            {
                entity.HasKey(e => e.CodeId)
                    .HasName("PK__Region_a__9A4BCC0CE28F2341");

                entity.ToTable("Region_additional_codes");

                entity.HasIndex(e => e.AdditionalCode)
                    .HasName("UQ__Region_a__A912306EBA6F6F52")
                    .IsUnique();

                entity.Property(e => e.CodeId)
                    .HasColumnName("code_id")
                    .ValueGeneratedNever();

                entity.Property(e => e.AdditionalCode)
                    .IsRequired()
                    .HasColumnName("additional_code")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.RegionId).HasColumnName("region_id");

                entity.HasOne(d => d.Region)
                    .WithMany(p => p.RegionAdditionalCodes)
                    .HasForeignKey(d => d.RegionId)
                    .HasConstraintName("FK__Region_ad__regio__6B24EA82");
            });

            modelBuilder.Entity<Regions>(entity =>
            {
                entity.HasKey(e => e.RegionId)
                    .HasName("PK__Regions__01146BAE1BBDA6A8");

                entity.HasIndex(e => e.IsoCode)
                    .HasName("UQ__Regions__153DD4A69840F3B1")
                    .IsUnique();

                entity.HasIndex(e => e.OkatoCode)
                    .HasName("UQ__Regions__0BA943813342B85F")
                    .IsUnique();

                entity.HasIndex(e => e.SubjectCode)
                    .HasName("UQ__Regions__CEACD9207B2CA9A0")
                    .IsUnique();

                entity.Property(e => e.RegionId)
                    .HasColumnName("region_id")
                    .ValueGeneratedNever();

                entity.Property(e => e.IsoCode)
                    .IsRequired()
                    .HasColumnName("iso_code")
                    .HasMaxLength(6);

                entity.Property(e => e.NameEn)
                    .IsRequired()
                    .HasColumnName("name_en")
                    .HasMaxLength(100);

                entity.Property(e => e.NameRu)
                    .IsRequired()
                    .HasColumnName("name_ru")
                    .HasMaxLength(100);

                entity.Property(e => e.OkatoCode)
                    .IsRequired()
                    .HasColumnName("okato_code")
                    .HasMaxLength(5);

                entity.Property(e => e.SubjectCode)
                    .IsRequired()
                    .HasColumnName("subject_code")
                    .HasMaxLength(5);
            });

            modelBuilder.Entity<TypeOfDrive>(entity =>
            {
                entity.ToTable("Type_of_drive");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .ValueGeneratedNever();

                entity.Property(e => e.TypeDriveName)
                    .IsRequired()
                    .HasColumnName("type_drive_name")
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Vehicles>(entity =>
            {
                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .ValueGeneratedNever();

                entity.Property(e => e.ColorNum).HasColumnName("color_num");

                entity.Property(e => e.EngineId).HasColumnName("engine_id");

                entity.Property(e => e.ModelId).HasColumnName("model_id");

                entity.Property(e => e.TypeOfDriveId).HasColumnName("type_of_drive_id");

                entity.Property(e => e.VehicleWeight).HasColumnName("vehicle_weight");

                entity.Property(e => e.VehicleYear).HasColumnName("vehicle_year");

                entity.Property(e => e.Vin)
                    .IsRequired()
                    .HasColumnName("VIN")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.ColorNumNavigation)
                    .WithMany(p => p.Vehicles)
                    .HasForeignKey(d => d.ColorNum)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Vehicles__color___5812160E");

                entity.HasOne(d => d.Engine)
                    .WithMany(p => p.Vehicles)
                    .HasForeignKey(d => d.EngineId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Vehicles__engine__6D0D32F4");

                entity.HasOne(d => d.Model)
                    .WithMany(p => p.Vehicles)
                    .HasForeignKey(d => d.ModelId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Vehicles__model___6E01572D");

                entity.HasOne(d => d.TypeOfDrive)
                    .WithMany(p => p.Vehicles)
                    .HasForeignKey(d => d.TypeOfDriveId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Vehicles__type_o__6EF57B66");
            });

            modelBuilder.Entity<VehiclesAndLicences>(entity =>
            {
                entity.HasKey(e => new { e.LicenceId, e.VehiclesId })
                    .HasName("PK__Vehicles__5927F87769223000");

                entity.ToTable("Vehicles_and_licences");

                entity.Property(e => e.LicenceId).HasColumnName("licence_id");

                entity.Property(e => e.VehiclesId).HasColumnName("vehicles_id");

                entity.HasOne(d => d.Licence)
                    .WithMany(p => p.VehiclesAndLicences)
                    .HasForeignKey(d => d.LicenceId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Vehicles___licen__6FE99F9F");

                entity.HasOne(d => d.Vehicles)
                    .WithMany(p => p.VehiclesAndLicences)
                    .HasForeignKey(d => d.VehiclesId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Vehicles___vehic__70DDC3D8");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
