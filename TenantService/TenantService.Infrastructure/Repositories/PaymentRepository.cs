using Dapper;
using TenantService.Application.DTOs.PaymentDto;
using TenantService.Application.Interfaces.IRepositories;
using TenantService.Infrastructure.Dapper;



namespace TenantService.Infrastructure.Repositories
{
   
    public class PaymentRepository(DapperContext ctx) : IPaymentRepository
    {
        public async Task<List<PaymentListDto>> GetAllAsync(Guid tenantId)
        {
            using var conn = ctx.CreateConnection();
            return (await conn.QueryAsync<PaymentListDto>(@"
            SELECT p.Id, i.InvoiceNumber, p.Amount,
                   pm.Name AS PaymentMethod, ps.Name AS Status,
                   p.PaidOn, p.TransactionRef
            FROM Payments p
            INNER JOIN Invoices i ON p.InvoiceId = i.Id
            INNER JOIN PaymentMethods pm ON p.PaymentMethodId = pm.Id
            INNER JOIN PaymentStatuses ps ON p.PaymentStatusId = ps.Id
            WHERE p.TenantId=@TenantId AND p.IsDeleted=0
            ORDER BY p.PaidOn DESC",
                new { TenantId = tenantId })).ToList();
        }

        public async Task<Guid> CreateAsync(Guid tenantId, CreatePaymentDto dto, Guid createdBy)
        {
            var id = Guid.NewGuid();
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            INSERT INTO Payments (Id,TenantId,InvoiceId,Amount,PaymentMethodId,PaymentStatusId,TransactionRef,CreatedBy)
            VALUES (@Id,@TenantId,@InvoiceId,@Amount,@PaymentMethodId,1,@TransactionRef,@CreatedBy)",
                new { Id = id, TenantId = tenantId, dto.InvoiceId, dto.Amount, dto.PaymentMethodId, dto.TransactionRef, CreatedBy = createdBy });
            return id;
        }

        public async Task<List<VendorPaymentDto>> GetVendorPaymentsAsync(Guid tenantId)
        {
            using var conn = ctx.CreateConnection();
            return (await conn.QueryAsync<VendorPaymentDto>(@"
            SELECT vp.Id, v.Name AS VendorName, vp.Amount, vp.PaymentDate,
                   vps.Name AS Status
            FROM VendorPayments vp
            INNER JOIN Vendors v ON vp.VendorId = v.Id
            INNER JOIN VendorPaymentStatuses vps ON vp.StatusId = vps.Id
            WHERE vp.TenantId=@TenantId AND vp.IsDeleted=0
            ORDER BY vp.PaymentDate DESC",
                new { TenantId = tenantId })).ToList();
        }

        public async Task<Guid> CreateVendorPaymentAsync(Guid tenantId, CreateVendorPaymentDto dto, Guid createdBy)
        {
            var id = Guid.NewGuid();
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            INSERT INTO VendorPayments (Id,TenantId,VendorId,Amount,PaymentDate,StatusId,CreatedBy)
            VALUES (@Id,@TenantId,@VendorId,@Amount,@PaymentDate,@StatusId,@CreatedBy)",
                new { Id = id, TenantId = tenantId, dto.VendorId, dto.Amount, dto.PaymentDate, dto.StatusId, CreatedBy = createdBy });
            return id;
        }
    }
}