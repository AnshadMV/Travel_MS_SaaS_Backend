using Dapper;
using TenantService.Infrastructure.Dapper;
using TenantService.Application.DTOs.InvoiceDto;
using TenantService.Application.Interfaces.IRepositories;

namespace TenantService.Infrastructure.Repositories
{

    
    public class InvoiceRepository(DapperContext ctx) : IInvoiceRepository
    {
        public async Task<List<InvoiceListDto>> GetAllAsync(Guid tenantId)
        {
            using var conn = ctx.CreateConnection();
            return (await conn.QueryAsync<InvoiceListDto>(@"
            SELECT i.Id, i.InvoiceNumber, i.TotalAmount,
                   ist.Name AS Status, i.IssuedOn, i.DueDate
            FROM Invoices i
            INNER JOIN InvoiceStatuses ist ON i.StatusId = ist.Id
            WHERE i.TenantId=@TenantId AND i.IsDeleted=0
            ORDER BY i.IssuedOn DESC",
                new { TenantId = tenantId })).ToList();
        }

        public async Task<InvoiceDetailDto?> GetByIdAsync(Guid tenantId, Guid id)
        {
            using var conn = ctx.CreateConnection();
            var inv = await conn.QueryFirstOrDefaultAsync<InvoiceDetailDto>(@"
            SELECT i.Id, i.InvoiceNumber, i.TotalAmount,
                   ist.Name AS Status, i.IssuedOn, i.DueDate
            FROM Invoices i
            INNER JOIN InvoiceStatuses ist ON i.StatusId = ist.Id
            WHERE i.TenantId=@TenantId AND i.Id=@Id AND i.IsDeleted=0",
                new { TenantId = tenantId, Id = id });

            if (inv == null) return null;

            inv.Items = (await conn.QueryAsync<InvoiceItemDto>(@"
            SELECT Description, Quantity, UnitPrice, Total
            FROM InvoiceItems
            WHERE InvoiceId=@Id AND IsDeleted=0", new { Id = id })).ToList();

            return inv;
        }

        public async Task<Guid> CreateAsync(Guid tenantId, CreateInvoiceDto dto, Guid createdBy)
        {
            var id = Guid.NewGuid();
            var invoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{id.ToString()[..6].ToUpper()}";

            using var conn = ctx.CreateConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            await conn.ExecuteAsync(@"
            INSERT INTO Invoices (Id,TenantId,ReferenceTypeId,ReferenceId,InvoiceNumber,TotalAmount,StatusId,DueDate,CreatedBy)
            VALUES (@Id,@TenantId,@ReferenceTypeId,@ReferenceId,@InvoiceNumber,@TotalAmount,1,@DueDate,@CreatedBy)",
                new { Id = id, TenantId = tenantId, dto.ReferenceTypeId, dto.ReferenceId, InvoiceNumber = invoiceNumber, dto.TotalAmount, dto.DueDate, CreatedBy = createdBy },
                tx);

            foreach (var item in dto.Items)
                await conn.ExecuteAsync(@"
                INSERT INTO InvoiceItems (Id,TenantId,InvoiceId,Description,Quantity,UnitPrice,Total,CreatedBy)
                VALUES (NEWID(),@TenantId,@InvoiceId,@Description,@Quantity,@UnitPrice,@Total,@CreatedBy)",
                    new { TenantId = tenantId, InvoiceId = id, item.Description, item.Quantity, item.UnitPrice, Total = item.Quantity * item.UnitPrice, CreatedBy = createdBy },
                    tx);

            tx.Commit();
            return id;
        }

        public async Task UpdateStatusAsync(Guid tenantId, Guid id, byte statusId, Guid modifiedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            UPDATE Invoices SET StatusId=@StatusId, ModifiedOn=GETUTCDATE(), ModifiedBy=@ModifiedBy
            WHERE TenantId=@TenantId AND Id=@Id AND IsDeleted=0",
                new { StatusId = statusId, ModifiedBy = modifiedBy, TenantId = tenantId, Id = id });
        }

        public async Task SoftDeleteAsync(Guid tenantId, Guid id, Guid deletedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            UPDATE Invoices SET IsDeleted=1, DeletedOn=GETUTCDATE(), DeletedBy=@DeletedBy
            WHERE TenantId=@TenantId AND Id=@Id",
                new { DeletedBy = deletedBy, TenantId = tenantId, Id = id });
        }
    }
}