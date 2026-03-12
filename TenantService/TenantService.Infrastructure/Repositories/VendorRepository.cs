
using Dapper;
using TenantService.Application.DTOs.VendorDto;
using TenantService.Application.Interfaces.IRepositories;
using TenantService.Infrastructure.Dapper;

namespace TenantService.Infrastructure.Repositories
{
    public class VendorRepository(DapperContext ctx) : IVendorRepository
    {
        // ── GET ALL VENDORS ───────────────────────────────────────
        public async Task<List<VendorListDto>> GetAllAsync(Guid tenantId)
        {
            using var conn = ctx.CreateConnection();
            var result = await conn.QueryAsync<VendorListDto>(@"
                SELECT v.Id, v.Name, vt.Name AS VendorType,
                       v.Phone, v.Rating, v.IsActive
                FROM Vendors v
                INNER JOIN VendorTypes vt ON v.VendorTypeId = vt.Id
                WHERE v.TenantId = @TenantId AND v.IsDeleted = 0
                ORDER BY v.Name",
                new { TenantId = tenantId });
            return result.ToList();
        }

        // ── GET VENDOR BY ID ──────────────────────────────────────
        public async Task<VendorListDto?> GetByIdAsync(Guid tenantId, Guid id)
        {
            using var conn = ctx.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<VendorListDto>(@"
                SELECT v.Id, v.Name, vt.Name AS VendorType,
                       v.Phone, v.Rating, v.IsActive
                FROM Vendors v
                INNER JOIN VendorTypes vt ON v.VendorTypeId = vt.Id
                WHERE v.TenantId = @TenantId AND v.Id = @Id AND v.IsDeleted = 0",
                new { TenantId = tenantId, Id = id });
        }

        // ── CREATE VENDOR ─────────────────────────────────────────
        public async Task<Guid> CreateAsync(Guid tenantId, CreateVendorDto dto, Guid createdBy)
        {
            var id = Guid.NewGuid();
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
                INSERT INTO Vendors
                    (Id, TenantId, Name, VendorTypeId, Phone, Email, CreatedBy)
                VALUES
                    (@Id, @TenantId, @Name, @VendorTypeId, @Phone, @Email, @CreatedBy)",
                new
                {
                    Id = id,
                    TenantId = tenantId,
                    dto.Name,
                    dto.VendorTypeId,
                    dto.Phone,
                    dto.Email,
                    CreatedBy = createdBy
                });
            return id;
        }

        // ── UPDATE VENDOR ─────────────────────────────────────────
        public async Task UpdateAsync(Guid tenantId, Guid id, UpdateVendorDto dto, Guid modifiedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
                UPDATE Vendors SET
                    Name       = COALESCE(@Name,   Name),
                    Phone      = COALESCE(@Phone,  Phone),
                    Email      = COALESCE(@Email,  Email),
                    Rating     = COALESCE(@Rating, Rating),
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @ModifiedBy
                WHERE TenantId = @TenantId AND Id = @Id AND IsDeleted = 0",
                new
                {
                    dto.Name,
                    dto.Phone,
                    dto.Email,
                    dto.Rating,
                    ModifiedBy = modifiedBy,
                    TenantId = tenantId,
                    Id = id
                });
        }

        // ── TOGGLE ACTIVE ─────────────────────────────────────────
        public async Task ToggleActiveAsync(Guid tenantId, Guid id, Guid modifiedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
                UPDATE Vendors SET
                    IsActive   = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @ModifiedBy
                WHERE TenantId = @TenantId AND Id = @Id AND IsDeleted = 0",
                new { ModifiedBy = modifiedBy, TenantId = tenantId, Id = id });
        }

        // ── SOFT DELETE ───────────────────────────────────────────
        public async Task SoftDeleteAsync(Guid tenantId, Guid id, Guid deletedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
                UPDATE Vendors SET
                    IsDeleted  = 1,
                    IsActive   = 0,
                    DeletedOn  = GETUTCDATE(),
                    DeletedBy  = @DeletedBy,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @DeletedBy
                WHERE TenantId = @TenantId AND Id = @Id AND IsDeleted = 0",
                new { DeletedBy = deletedBy, TenantId = tenantId, Id = id });
        }

        // ── GET ALL INVENTORY ITEMS ───────────────────────────────
        public async Task<List<InventoryItemDto>> GetInventoryAsync(Guid tenantId)
        {
            using var conn = ctx.CreateConnection();
            var result = await conn.QueryAsync<InventoryItemDto>(@"
                SELECT ii.Id, ii.Name, it.Name AS InventoryType,
                       v.Name AS VendorName, ii.Capacity,
                       ii.BasePrice, ii.IsActive
                FROM InventoryItems ii
                INNER JOIN InventoryTypes it ON ii.InventoryTypeId = it.Id
                INNER JOIN Vendors v         ON ii.VendorId        = v.Id
                WHERE ii.TenantId = @TenantId AND ii.IsDeleted = 0
                ORDER BY ii.Name",
                new { TenantId = tenantId });
            return result.ToList();
        }

        // ── CREATE INVENTORY ITEM ─────────────────────────────────
        public async Task<Guid> CreateInventoryItemAsync(
            Guid tenantId, CreateInventoryItemDto dto, Guid createdBy)
        {
            var id = Guid.NewGuid();
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
                INSERT INTO InventoryItems
                    (Id, TenantId, VendorId, Name, InventoryTypeId,
                     Capacity, BasePrice, CreatedBy)
                VALUES
                    (@Id, @TenantId, @VendorId, @Name, @InventoryTypeId,
                     @Capacity, @BasePrice, @CreatedBy)",
                new
                {
                    Id = id,
                    TenantId = tenantId,
                    dto.VendorId,
                    dto.Name,
                    dto.InventoryTypeId,
                    dto.Capacity,
                    dto.BasePrice,
                    CreatedBy = createdBy
                });
            return id;
        }

        // ── SOFT DELETE INVENTORY ITEM ────────────────────────────
        public async Task SoftDeleteInventoryItemAsync(
            Guid tenantId, Guid itemId, Guid deletedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
                UPDATE InventoryItems SET
                    IsDeleted  = 1,
                    IsActive   = 0,
                    DeletedOn  = GETUTCDATE(),
                    DeletedBy  = @DeletedBy,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @DeletedBy
                WHERE TenantId = @TenantId AND Id = @ItemId AND IsDeleted = 0",
                new { DeletedBy = deletedBy, TenantId = tenantId, ItemId = itemId });
        }
    }
}

