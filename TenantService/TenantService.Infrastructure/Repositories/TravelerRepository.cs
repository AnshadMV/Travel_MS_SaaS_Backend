
using Dapper;
using TenantService.Application.DTOs.TravelerDto;
using TenantService.Application.Interfaces.IRepositories;
using TenantService.Infrastructure.Dapper;

namespace TenantService.Infrastructure.Repositories
{
    public class TravelerRepository(DapperContext ctx) : ITravelerRepository
    {
        // ── GET ALL TRAVELERS ─────────────────────────────────────
        public async Task<List<TravelerListDto>> GetAllAsync(Guid tenantId)
        {
            using var conn = ctx.CreateConnection();
            var result = await conn.QueryAsync<TravelerListDto>(@"
                SELECT Id, Name, Phone, Email, CreatedOn
                FROM Travelers
                WHERE TenantId = @TenantId AND IsDeleted = 0
                ORDER BY Name",
                new { TenantId = tenantId });
            return result.ToList();
        }

        // ── GET TRAVELER BY ID (with documents) ───────────────────
        public async Task<TravelerDetailDto?> GetByIdAsync(Guid tenantId, Guid id)
        {
            using var conn = ctx.CreateConnection();

            // Fetch base traveler
            var traveler = await conn.QueryFirstOrDefaultAsync<TravelerDetailDto>(@"
                SELECT Id, Name, Phone, Email,
                       PassportNumber, DateOfBirth, CreatedOn
                FROM Travelers
                WHERE TenantId = @TenantId AND Id = @Id AND IsDeleted = 0",
                new { TenantId = tenantId, Id = id });

            if (traveler == null) return null;

            // Fetch associated documents
            traveler.Documents = (await conn.QueryAsync<TravelerDocumentDto>(@"
                SELECT td.Id, dt.Name AS DocumentType, td.FileUrl
                FROM TravelerDocuments td
                INNER JOIN DocumentTypes dt ON td.DocumentTypeId = dt.Id
                WHERE td.TravelerId = @TravelerId
                  AND td.TenantId   = @TenantId
                  AND td.IsDeleted  = 0",
                new { TravelerId = id, TenantId = tenantId })).ToList();

            return traveler;
        }

        // ── CREATE TRAVELER ───────────────────────────────────────
        public async Task<Guid> CreateAsync(
            Guid tenantId, CreateTravelerDto dto, Guid createdBy)
        {
            var id = Guid.NewGuid();
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
                INSERT INTO Travelers
                    (Id, TenantId, Name, Phone, Email,
                     PassportNumber, DateOfBirth, CreatedBy)
                VALUES
                    (@Id, @TenantId, @Name, @Phone, @Email,
                     @PassportNumber, @DateOfBirth, @CreatedBy)",
                new
                {
                    Id = id,
                    TenantId = tenantId,
                    dto.Name,
                    dto.Phone,
                    dto.Email,
                    dto.PassportNumber,
                    dto.DateOfBirth,
                    CreatedBy = createdBy
                });
            return id;
        }

        // ── UPDATE TRAVELER ───────────────────────────────────────
        public async Task UpdateAsync(
            Guid tenantId, Guid id, UpdateTravelerDto dto, Guid modifiedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
                UPDATE Travelers SET
                    Name           = COALESCE(@Name,           Name),
                    Phone          = COALESCE(@Phone,          Phone),
                    Email          = COALESCE(@Email,          Email),
                    PassportNumber = COALESCE(@PassportNumber, PassportNumber),
                    ModifiedOn     = GETUTCDATE(),
                    ModifiedBy     = @ModifiedBy
                WHERE TenantId = @TenantId AND Id = @Id AND IsDeleted = 0",
                new
                {
                    dto.Name,
                    dto.Phone,
                    dto.Email,
                    dto.PassportNumber,
                    ModifiedBy = modifiedBy,
                    TenantId = tenantId,
                    Id = id
                });
        }

        // ── SOFT DELETE TRAVELER ──────────────────────────────────
        public async Task SoftDeleteAsync(Guid tenantId, Guid id, Guid deletedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
                UPDATE Travelers SET
                    IsDeleted  = 1,
                    DeletedOn  = GETUTCDATE(),
                    DeletedBy  = @DeletedBy,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @DeletedBy
                WHERE TenantId = @TenantId AND Id = @Id AND IsDeleted = 0",
                new { DeletedBy = deletedBy, TenantId = tenantId, Id = id });
        }

        // ── ADD DOCUMENT ──────────────────────────────────────────
        public async Task AddDocumentAsync(
            Guid tenantId, Guid travelerId,
            AddTravelerDocumentDto dto, Guid createdBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
                INSERT INTO TravelerDocuments
                    (Id, TenantId, TravelerId, DocumentTypeId, FileUrl, CreatedBy)
                VALUES
                    (NEWID(), @TenantId, @TravelerId, @DocumentTypeId, @FileUrl, @CreatedBy)",
                new
                {
                    TenantId = tenantId,
                    TravelerId = travelerId,
                    dto.DocumentTypeId,
                    dto.FileUrl,
                    CreatedBy = createdBy
                });
        }

        // ── REMOVE DOCUMENT ───────────────────────────────────────
        public async Task RemoveDocumentAsync(
            Guid tenantId, Guid documentId, Guid deletedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
                UPDATE TravelerDocuments SET
                    IsDeleted  = 1,
                    DeletedOn  = GETUTCDATE(),
                    DeletedBy  = @DeletedBy,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @DeletedBy
                WHERE TenantId = @TenantId AND Id = @DocumentId AND IsDeleted = 0",
                new { DeletedBy = deletedBy, TenantId = tenantId, DocumentId = documentId });
        }
    }
}
