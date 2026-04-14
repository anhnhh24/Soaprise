using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public partial class EcommerceCosmeticsContext : DbContext
{
    public EcommerceCosmeticsContext()
    {
    }

    public EcommerceCosmeticsContext(DbContextOptions<EcommerceCosmeticsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AdministrativeRegion> AdministrativeRegions { get; set; }

    public virtual DbSet<AdministrativeUnit> AdministrativeUnits { get; set; }

    public virtual DbSet<Brand> Brands { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Coupon> Coupons { get; set; }

    public virtual DbSet<CouponUsage> CouponUsages { get; set; }

    public virtual DbSet<Domain.Models.File> Files { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductReview> ProductReviews { get; set; }

    public virtual DbSet<ProductVariant> ProductVariants { get; set; }

    public virtual DbSet<Province> Provinces { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<ShoppingCart> ShoppingCarts { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Userotp> Userotps { get; set; }

    public virtual DbSet<Usertoken> Usertokens { get; set; }
    public virtual DbSet<UserAddress> UserAddresses { get; set; }

    public virtual DbSet<Ward> Wards { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=3.27.196.97;port=3306;database=ECommerceCosmetics;user=dev;password=123@abc", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.43-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<AdministrativeRegion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("administrative_regions");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CodeName)
                .HasMaxLength(255)
                .HasColumnName("code_name");
            entity.Property(e => e.CodeNameEn)
                .HasMaxLength(255)
                .HasColumnName("code_name_en");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.NameEn)
                .HasMaxLength(255)
                .HasColumnName("name_en");
        });

        modelBuilder.Entity<AdministrativeUnit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("administrative_units");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CodeName)
                .HasMaxLength(255)
                .HasColumnName("code_name");
            entity.Property(e => e.CodeNameEn)
                .HasMaxLength(255)
                .HasColumnName("code_name_en");
            entity.Property(e => e.FullName)
                .HasMaxLength(255)
                .HasColumnName("full_name");
            entity.Property(e => e.FullNameEn)
                .HasMaxLength(255)
                .HasColumnName("full_name_en");
            entity.Property(e => e.ShortName)
                .HasMaxLength(255)
                .HasColumnName("short_name");
            entity.Property(e => e.ShortNameEn)
                .HasMaxLength(255)
                .HasColumnName("short_name_en");
        });

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.IsActive, "IX_Brands_IsActive");

            entity.HasIndex(e => e.Name, "IX_Brands_Name").IsUnique();

            entity.Property(e => e.Country)
                .HasMaxLength(100)
                .HasComment("Country of origin");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.IsActive, "IX_Categories_IsActive");

            entity.HasIndex(e => e.IsFeatured, "IX_Categories_IsFeatured");

            entity.HasIndex(e => e.Name, "IX_Categories_Name");

            entity.HasIndex(e => e.SortOrder, "IX_Categories_SortOrder");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.IsFeatured).HasComment("Show on homepage");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<Coupon>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.CouponCode, "CouponCode").IsUnique();

            entity.HasIndex(e => e.CreatedBy, "IX_Coupons_CreatedBy");

            entity.HasIndex(e => e.IsActive, "IX_Coupons_IsActive");

            entity.HasIndex(e => new { e.ValidFrom, e.ValidTo }, "IX_Coupons_ValidPeriod");

            entity.Property(e => e.CouponCode).HasMaxLength(50);
            entity.Property(e => e.CouponName).HasMaxLength(255);
            entity.Property(e => e.CouponType).HasColumnType("enum('percentage','fixed_amount','free_shipping')");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.DiscountValue)
                .HasPrecision(10, 2)
                .HasComment("Percentage or fixed amount");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.MaxDiscountAmount)
                .HasPrecision(10, 2)
                .HasComment("Max discount for percentage coupons");
            entity.Property(e => e.MinOrderAmount).HasPrecision(10, 2);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");
            entity.Property(e => e.UsageLimit).HasComment("Total usage limit, null = unlimited");
            entity.Property(e => e.UsageLimitPerUser).HasDefaultValueSql("'1'");
            entity.Property(e => e.ValidFrom).HasColumnType("datetime");
            entity.Property(e => e.ValidTo).HasColumnType("datetime");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Coupons)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Coupons_CreatedBy");
        });

        modelBuilder.Entity<CouponUsage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.CouponId, "IX_CouponUsages_CouponId");

            entity.HasIndex(e => new { e.CouponId, e.UserId }, "IX_CouponUsages_CouponUser");

            entity.HasIndex(e => e.OrderId, "IX_CouponUsages_OrderId");

            entity.HasIndex(e => e.UserId, "IX_CouponUsages_UserId");

            entity.Property(e => e.DiscountAmount).HasPrecision(10, 2);
            entity.Property(e => e.UsedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Coupon).WithMany(p => p.CouponUsages)
                .HasForeignKey(d => d.CouponId)
                .HasConstraintName("FK_CouponUsages_Coupons");

            entity.HasOne(d => d.Order).WithMany(p => p.CouponUsages)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_CouponUsages_Orders");

            entity.HasOne(d => d.User).WithMany(p => p.CouponUsages)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_CouponUsages_Users");
        });

        modelBuilder.Entity<Domain.Models.File>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.UseCollation("utf8mb4_0900_ai_ci");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.FileName).HasMaxLength(255);
            entity.Property(e => e.FilePath).HasMaxLength(500);
            entity.Property(e => e.FileType).HasMaxLength(50);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.OrderDate, "IX_Orders_OrderDate");

            entity.HasIndex(e => e.OrderNumber, "IX_Orders_OrderNumber").IsUnique();

            entity.HasIndex(e => e.OrderStatus, "IX_Orders_OrderStatus");

            entity.HasIndex(e => e.PaymentStatus, "IX_Orders_PaymentStatus");

            entity.HasIndex(e => e.UserId, "IX_Orders_UserId");

            entity.Property(e => e.AdminNotes).HasColumnType("text");
            entity.Property(e => e.ConfirmedAt).HasColumnType("datetime");
            entity.Property(e => e.CouponCode).HasMaxLength(50);
            entity.Property(e => e.CustomerNotes).HasColumnType("text");
            entity.Property(e => e.DeliveredAt).HasColumnType("datetime");
            entity.Property(e => e.DiscountAmount).HasPrecision(15, 2);
            entity.Property(e => e.OrderDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.OrderNumber).HasMaxLength(50);
            entity.Property(e => e.OrderStatus)
                .HasDefaultValueSql("'Pending'")
                .HasColumnType("enum('Pending','Confirmed','Processing','Shipped','Delivered','Cancelled')");
            entity.Property(e => e.PaymentMethod)
                .HasDefaultValueSql("'COD'")
                .HasColumnType("enum('COD','VNPay','BankTransfer','Credit')");
            entity.Property(e => e.PaymentStatus)
                .HasDefaultValueSql("'Pending'")
                .HasColumnType("enum('Pending','Paid','Failed','Refunded')");
            entity.Property(e => e.ShippingAddress).HasColumnType("text");
            entity.Property(e => e.ShippingFee).HasPrecision(10, 2);
            entity.Property(e => e.ShippingFullName).HasMaxLength(255);
            entity.Property(e => e.ShippingMethod)
                .HasMaxLength(100)
                .HasDefaultValueSql("'Standard'");
            entity.Property(e => e.ShippingPhone).HasMaxLength(20);
            entity.Property(e => e.SubTotal).HasPrecision(15, 2);
            entity.Property(e => e.TotalAmount).HasPrecision(15, 2);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_Users");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.OrderId, "IX_OrderItems_OrderId");

            entity.HasIndex(e => e.ProductId, "IX_OrderItems_ProductId");

            entity.HasIndex(e => e.VariantId, "IX_OrderItems_VariantId");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.ProductName)
                .HasMaxLength(255)
                .HasComment("Product name at time of order");
            entity.Property(e => e.TotalPrice).HasPrecision(15, 2);
            entity.Property(e => e.UnitPrice).HasPrecision(10, 2);
            entity.Property(e => e.VariantName)
                .HasMaxLength(255)
                .HasComment("Variant name: Đỏ Ruby - 120ml");
            entity.Property(e => e.VariantSku)
                .HasMaxLength(100)
                .HasComment("SKU at time of order")
                .HasColumnName("VariantSKU");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_OrderItems_Orders");

            entity.HasOne(d => d.Product).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_Products");

            entity.HasOne(d => d.Variant).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.VariantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_Variants");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.OrderId, "IX_Payments_OrderId");

            entity.HasIndex(e => e.PaymentStatus, "IX_Payments_PaymentStatus");

            entity.HasIndex(e => e.TransactionId, "IX_Payments_TransactionId");

            entity.Property(e => e.Amount).HasPrecision(15, 2);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .HasDefaultValueSql("'VND'");
            entity.Property(e => e.FailureReason).HasColumnType("text");
            entity.Property(e => e.PaymentMethod).HasColumnType("enum('COD','VNPay','BankTransfer','Credit')");
            entity.Property(e => e.PaymentStatus)
                .HasDefaultValueSql("'Pending'")
                .HasColumnType("enum('Pending','Paid','Failed','Refunded')");
            entity.Property(e => e.ProcessedAt).HasColumnType("datetime");
            entity.Property(e => e.ReferenceNumber)
                .HasMaxLength(255)
                .HasComment("Internal reference");
            entity.Property(e => e.TransactionId).HasComment("External transaction ID");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");

            entity.HasOne(d => d.Order).WithMany(p => p.Payments)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_Payments_Orders");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.CategoryId, "FK_Products_Categories");

            entity.HasIndex(e => e.BrandId, "IX_Products_BrandId");

            entity.HasIndex(e => e.CreatedBy, "IX_Products_CreatedBy");

            entity.HasIndex(e => e.IsActive, "IX_Products_IsActive");

            entity.HasIndex(e => e.IsFeatured, "IX_Products_IsFeatured");

            entity.HasIndex(e => new { e.MinPrice, e.MaxPrice }, "IX_Products_PriceRange");

            entity.HasIndex(e => e.Sku, "IX_Products_SKU").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.HowToUse)
                .HasComment("Usage instructions")
                .HasColumnType("text");
            entity.Property(e => e.Ingredients)
                .HasComment("Product ingredients")
                .HasColumnType("text");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.MaxPrice)
                .HasPrecision(10, 2)
                .HasComment("Highest variant price");
            entity.Property(e => e.MetaDescription).HasMaxLength(500);
            entity.Property(e => e.MetaTitle).HasMaxLength(255);
            entity.Property(e => e.MinPrice)
                .HasPrecision(10, 2)
                .HasComment("Lowest variant price");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.ShortDescription).HasMaxLength(500);
            entity.Property(e => e.Sku)
                .HasMaxLength(100)
                .HasColumnName("SKU");
            entity.Property(e => e.TotalStock).HasComment("Sum of all variant stocks");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");
            entity.Property(e => e.Weight)
                .HasPrecision(8, 2)
                .HasComment("Weight in grams");

            entity.HasOne(d => d.Brand).WithMany(p => p.Products)
                .HasForeignKey(d => d.BrandId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Products_Brands");

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Products_Categories");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Products_CreatedBy");
        });

        modelBuilder.Entity<ProductReview>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.ApprovedBy, "FK_ProductReviews_ApprovedBy");

            entity.HasIndex(e => e.OrderId, "FK_ProductReviews_Orders");

            entity.HasIndex(e => e.IsApproved, "IX_ProductReviews_IsApproved");

            entity.HasIndex(e => e.ProductId, "IX_ProductReviews_ProductId");

            entity.HasIndex(e => e.Rating, "IX_ProductReviews_Rating");

            entity.HasIndex(e => e.UserId, "IX_ProductReviews_UserId");

            entity.HasIndex(e => e.VariantId, "IX_ProductReviews_VariantId");

            entity.HasIndex(e => new { e.UserId, e.ProductId, e.OrderId }, "UK_ProductReviews_User_Product_Order").IsUnique();

            entity.Property(e => e.ApprovedAt).HasColumnType("datetime");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.HelpfulCount).HasComment("Number of helpful votes");
            entity.Property(e => e.IsVerifiedPurchase).HasComment("Bought this product");
            entity.Property(e => e.OrderId).HasComment("Link to purchase for verification");
            entity.Property(e => e.Rating).HasComment("1-5 stars");
            entity.Property(e => e.ReviewContent).HasColumnType("text");
            entity.Property(e => e.ReviewImages)
                .HasComment("JSON array of image URLs")
                .HasColumnType("text");
            entity.Property(e => e.ReviewTitle).HasMaxLength(255);
            entity.Property(e => e.VariantId).HasComment("Review for specific variant");

            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.ProductReviewApprovedByNavigations)
                .HasForeignKey(d => d.ApprovedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_ProductReviews_ApprovedBy");

            entity.HasOne(d => d.Order).WithMany(p => p.ProductReviews)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_ProductReviews_Orders");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductReviews)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK_ProductReviews_Products");

            entity.HasOne(d => d.User).WithMany(p => p.ProductReviewUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_ProductReviews_Users");

            entity.HasOne(d => d.Variant).WithMany(p => p.ProductReviews)
                .HasForeignKey(d => d.VariantId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_ProductReviews_Variants");
        });

        modelBuilder.Entity<ProductVariant>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.IsActive, "IX_ProductVariants_IsActive");

            entity.HasIndex(e => e.IsDefault, "IX_ProductVariants_IsDefault");

            entity.HasIndex(e => e.ProductId, "IX_ProductVariants_ProductId");

            entity.HasIndex(e => e.SortOrder, "IX_ProductVariants_SortOrder");

            entity.HasIndex(e => e.StockQuantity, "IX_ProductVariants_StockQuantity");

            entity.HasIndex(e => e.VariantSku, "IX_ProductVariants_VariantSKU").IsUnique();

            entity.Property(e => e.AvailableQuantity)
                .HasComputedColumnSql("`StockQuantity` - `ReservedQuantity`", true)
                .HasComment("Computed field");
            entity.Property(e => e.ComparePrice)
                .HasPrecision(10, 2)
                .HasComment("Strikethrough price");
            entity.Property(e => e.CostPrice)
                .HasPrecision(10, 2)
                .HasComment("Cost price for admin");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.IsDefault).HasComment("Default variant to show");
            entity.Property(e => e.LowStockThreshold).HasDefaultValueSql("'5'");
            entity.Property(e => e.Price).HasPrecision(10, 2);
            entity.Property(e => e.SortOrder).HasComment("Display order");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");
            entity.Property(e => e.VariantDescription).HasColumnType("text");
            entity.Property(e => e.VariantName)
                .HasMaxLength(255)
                .HasComment("Complete: Đỏ Ruby - 120ml");
            entity.Property(e => e.VariantSku)
                .HasMaxLength(100)
                .HasColumnName("VariantSKU");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductVariants)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK_ProductVariants_Products");
        });

        modelBuilder.Entity<Province>(entity =>
        {
            entity.HasKey(e => e.Code).HasName("PRIMARY");

            entity.ToTable("provinces");

            entity.HasIndex(e => e.AdministrativeUnitId, "idx_provinces_unit");

            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.AdministrativeUnitId).HasColumnName("administrative_unit_id");
            entity.Property(e => e.CodeName)
                .HasMaxLength(255)
                .HasColumnName("code_name");
            entity.Property(e => e.FullName)
                .HasMaxLength(255)
                .HasColumnName("full_name");
            entity.Property(e => e.FullNameEn)
                .HasMaxLength(255)
                .HasColumnName("full_name_en");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.NameEn)
                .HasMaxLength(255)
                .HasColumnName("name_en");

            entity.HasOne(d => d.AdministrativeUnit).WithMany(p => p.Provinces)
                .HasForeignKey(d => d.AdministrativeUnitId)
                .HasConstraintName("provinces_administrative_unit_id_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.IsActive, "IX_Roles_IsActive");

            entity.HasIndex(e => e.RoleName, "IX_Roles_RoleName").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.Permissions)
                .HasComment("JSON array of permissions")
                .HasColumnType("text");
            entity.Property(e => e.RoleName).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<ShoppingCart>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.ProductId, "IX_ShoppingCarts_ProductId");

            entity.HasIndex(e => e.UserId, "IX_ShoppingCarts_UserId");

            entity.HasIndex(e => e.VariantId, "IX_ShoppingCarts_VariantId");

            entity.HasIndex(e => new { e.UserId, e.VariantId }, "UK_ShoppingCarts_User_Variant").IsUnique();

            entity.Property(e => e.AddedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Quantity).HasDefaultValueSql("'1'");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");

            entity.HasOne(d => d.Product).WithMany(p => p.ShoppingCarts)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK_ShoppingCarts_Products");

            entity.HasOne(d => d.User).WithMany(p => p.ShoppingCarts)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_ShoppingCarts_Users");

            entity.HasOne(d => d.Variant).WithMany(p => p.ShoppingCarts)
                .HasForeignKey(d => d.VariantId)
                .HasConstraintName("FK_ShoppingCarts_Variants");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.Email, "Email").IsUnique();

            entity.HasIndex(e => e.IsActive, "IX_Users_IsActive");


            entity.HasIndex(e => e.RoleId, "IX_Users_RoleId");

            entity.HasIndex(e => e.UserName, "IX_Users_UserName").IsUnique();


            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(320);
            entity.Property(e => e.FullName).HasMaxLength(255);
            entity.Property(e => e.Gender).HasColumnType("enum('Male','Female','Other')");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.PasswordHash).HasMaxLength(500);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");
            entity.Property(e => e.UserName).HasMaxLength(100);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Roles");

        });

        modelBuilder.Entity<Userotp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("userotp");

            entity.HasIndex(e => e.Email, "IX_userotp_Email");

            entity.HasIndex(e => new { e.Email, e.ExpiredDate }, "IX_userotp_Email_ExpiredDate");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreateAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasComment("Ngày tạo mã")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(320);
            entity.Property(e => e.ExpiredDate)
                .HasComment("Thời gian mã hết hạn")
                .HasColumnType("datetime");
            entity.Property(e => e.IsDelete)
                .HasDefaultValueSql("b'0'")
                .HasComment("Trạng thái : 0.Chưa xóa 1.Đã xóa")
                .HasColumnType("bit(1)");
            entity.Property(e => e.OtpCode)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasComment("Thời gian cập nhật gần nhất")
                .HasColumnType("datetime");

            entity.HasOne(d => d.EmailNavigation).WithMany(p => p.Userotps)
                .HasPrincipalKey(p => p.Email)
                .HasForeignKey(d => d.Email)
                .HasConstraintName("FK_userotp_Users");
        });

        modelBuilder.Entity<Usertoken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("usertoken");

            entity.HasIndex(e => e.UserId, "IX_usertoken_UserID");

            entity.HasIndex(e => new { e.UserId, e.ExpiredDate }, "IX_usertoken_UserID_ExpiredDate");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreateAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasComment("Thời gian tạo")
                .HasColumnType("datetime");
            entity.Property(e => e.ExpiredDate)
                .HasComment("Thời gian hết hạn")
                .HasColumnType("datetime");
            entity.Property(e => e.IsDelete)
                .HasDefaultValueSql("b'0'")
                .HasComment("Trạng thái : 0.Chưa xóa 1.Đã xóa")
                .HasColumnType("bit(1)");
            entity.Property(e => e.IsRememberPassword).HasColumnType("bit(1)");
            entity.Property(e => e.Token).HasColumnType("text");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasComment("Lần cuối cập nhật")
                .HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Usertokens)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_usertoken_Users");
        });

        modelBuilder.Entity<Ward>(entity =>
        {
            entity.HasKey(e => e.Code).HasName("PRIMARY");

            entity.ToTable("wards");

            entity.HasIndex(e => e.ProvinceCode, "idx_wards_province");

            entity.HasIndex(e => e.AdministrativeUnitId, "idx_wards_unit");

            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.AdministrativeUnitId).HasColumnName("administrative_unit_id");
            entity.Property(e => e.CodeName)
                .HasMaxLength(255)
                .HasColumnName("code_name");
            entity.Property(e => e.FullName)
                .HasMaxLength(255)
                .HasColumnName("full_name");
            entity.Property(e => e.FullNameEn)
                .HasMaxLength(255)
                .HasColumnName("full_name_en");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.NameEn)
                .HasMaxLength(255)
                .HasColumnName("name_en");
            entity.Property(e => e.ProvinceCode)
                .HasMaxLength(20)
                .HasColumnName("province_code");

            entity.HasOne(d => d.AdministrativeUnit).WithMany(p => p.Wards)
                .HasForeignKey(d => d.AdministrativeUnitId)
                .HasConstraintName("wards_administrative_unit_id_fkey");

            entity.HasOne(d => d.ProvinceCodeNavigation).WithMany(p => p.Wards)
                .HasForeignKey(d => d.ProvinceCode)
                .HasConstraintName("wards_province_code_fkey");
        });
        modelBuilder.Entity<UserAddress>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("user_addresses");

            entity.HasIndex(e => e.UserId, "IX_UserAddresses_UserId");
            entity.HasIndex(e => e.ProvinceCode, "IX_UserAddresses_ProvinceCode");
            entity.HasIndex(e => e.WardCode, "IX_UserAddresses_WardCode");

            entity.Property(e => e.Id)
                .HasColumnType("char(36)")
                .HasColumnName("Id");

            entity.Property(e => e.UserId)
                .HasColumnType("char(36)")
                .HasColumnName("UserId");

            entity.Property(e => e.AddressLine)
                .HasColumnType("text")
                .IsRequired();

            entity.Property(e => e.ProvinceCode)
                .HasMaxLength(20)
                .HasColumnName("province_code");

            entity.Property(e => e.WardCode)
                .HasMaxLength(20)
                .HasColumnName("ward_code");

            entity.Property(e => e.RecipientName).HasMaxLength(255);
            entity.Property(e => e.RecipientPhone).HasMaxLength(20);

            entity.Property(e => e.IsDefault)
                .HasDefaultValueSql("b'0'");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");

            entity.HasOne(d => d.User)
                .WithMany(p => p.UserAddresses)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_UserAddresses_Users");
        });
        OnModelCreatingPartial(modelBuilder);
    }
       
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
