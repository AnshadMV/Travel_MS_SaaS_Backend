
using Dapper;
using TenantService.Infrastructure.Dapper;

using TenantService.Application.DTOs.EmployeeDto;
using TenantService.Application.Interfaces.IRepositories;

namespace TenantService.Infrastructure.Repositories
{
    public class EmployeeRepository(DapperContext ctx) : IEmployeeRepository
    {
        public async Task<List<EmployeeListDto>> GetAllAsync(Guid tenantId)
        {
            using var conn = ctx.CreateConnection();
            return (await conn.QueryAsync<EmployeeListDto>(@"
            SELECT e.Id, e.Name, er.Name AS Role, e.Phone, e.Email, e.IsActive
            FROM Employees e
            INNER JOIN EmployeeRoles er ON e.RoleId = er.Id
            WHERE e.TenantId=@TenantId AND e.IsDeleted=0
            ORDER BY e.Name", new { TenantId = tenantId })).ToList();
        }

        public async Task<EmployeeDetailDto?> GetByIdAsync(Guid tenantId, Guid id)
        {
            using var conn = ctx.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<EmployeeDetailDto>(@"
            SELECT e.Id, e.Name, er.Name AS Role, e.Phone, e.Email, e.IsActive, e.Salary, e.CreatedOn
            FROM Employees e
            INNER JOIN EmployeeRoles er ON e.RoleId = er.Id
            WHERE e.TenantId=@TenantId AND e.Id=@Id AND e.IsDeleted=0",
                new { TenantId = tenantId, Id = id });
        }

        public async Task<Guid> CreateAsync(Guid tenantId, CreateEmployeeDto dto, Guid createdBy)
        {
            var id = Guid.NewGuid();
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            INSERT INTO Employees (Id,TenantId,Name,RoleId,Phone,Email,Salary,CreatedBy)
            VALUES (@Id,@TenantId,@Name,@RoleId,@Phone,@Email,@Salary,@CreatedBy)",
                new { Id = id, TenantId = tenantId, dto.Name, dto.RoleId, dto.Phone, dto.Email, dto.Salary, CreatedBy = createdBy });
            return id;
        }

        public async Task UpdateAsync(Guid tenantId, Guid id, UpdateEmployeeDto dto, Guid modifiedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            UPDATE Employees SET
                Name=COALESCE(@Name,Name), Phone=COALESCE(@Phone,Phone),
                Email=COALESCE(@Email,Email), Salary=COALESCE(@Salary,Salary),
                ModifiedOn=GETUTCDATE(), ModifiedBy=@ModifiedBy
            WHERE TenantId=@TenantId AND Id=@Id AND IsDeleted=0",
                new { dto.Name, dto.Phone, dto.Email, dto.Salary, ModifiedBy = modifiedBy, TenantId = tenantId, Id = id });
        }

        public async Task ToggleActiveAsync(Guid tenantId, Guid id, Guid modifiedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            UPDATE Employees SET IsActive=CASE WHEN IsActive=1 THEN 0 ELSE 1 END,
            ModifiedOn=GETUTCDATE(), ModifiedBy=@ModifiedBy
            WHERE TenantId=@TenantId AND Id=@Id AND IsDeleted=0",
                new { ModifiedBy = modifiedBy, TenantId = tenantId, Id = id });
        }

        public async Task SoftDeleteAsync(Guid tenantId, Guid id, Guid deletedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            UPDATE Employees SET IsDeleted=1, DeletedOn=GETUTCDATE(), DeletedBy=@DeletedBy
            WHERE TenantId=@TenantId AND Id=@Id AND IsDeleted=0",
                new { DeletedBy = deletedBy, TenantId = tenantId, Id = id });
        }

        public async Task MarkAttendanceAsync(Guid tenantId, MarkAttendanceDto dto, Guid createdBy)
        {
            using var conn = ctx.CreateConnection();
            // MERGE handles duplicate (EmployeeId, Date) unique constraint
            await conn.ExecuteAsync(@"
            MERGE Attendance AS target
            USING (SELECT @EmployeeId AS EmployeeId, @Date AS Date) AS src
            ON target.EmployeeId = src.EmployeeId AND target.Date = src.Date
            WHEN MATCHED THEN
                UPDATE SET StatusId=@StatusId, ModifiedOn=GETUTCDATE(), ModifiedBy=@CreatedBy
            WHEN NOT MATCHED THEN
                INSERT (Id,TenantId,EmployeeId,Date,StatusId,CreatedBy)
                VALUES (NEWID(),@TenantId,@EmployeeId,@Date,@StatusId,@CreatedBy);",
                new { TenantId = tenantId, dto.EmployeeId, dto.Date, dto.StatusId, CreatedBy = createdBy });
        }

        public async Task<List<AttendanceDto>> GetAttendanceAsync(Guid tenantId, Guid employeeId, DateTime from, DateTime to)
        {
            using var conn = ctx.CreateConnection();
            return (await conn.QueryAsync<AttendanceDto>(@"
            SELECT a.Id, a.EmployeeId, e.Name AS EmployeeName, a.Date, ats.Name AS Status
            FROM Attendance a
            INNER JOIN Employees e ON a.EmployeeId = e.Id
            INNER JOIN AttendanceStatuses ats ON a.StatusId = ats.Id
            WHERE a.TenantId=@TenantId AND a.EmployeeId=@EmployeeId
              AND a.Date BETWEEN @From AND @To AND a.IsDeleted=0
            ORDER BY a.Date DESC",
                new { TenantId = tenantId, EmployeeId = employeeId, From = from, To = to })).ToList();
        }

        public async Task<Guid> CreatePayrollAsync(Guid tenantId, CreatePayrollDto dto, Guid createdBy)
        {
            var id = Guid.NewGuid();
            var net = dto.BaseSalary - dto.Deductions;
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            INSERT INTO Payrolls (Id,TenantId,EmployeeId,Month,Year,BaseSalary,Deductions,NetSalary,CreatedBy)
            VALUES (@Id,@TenantId,@EmployeeId,@Month,@Year,@BaseSalary,@Deductions,@NetSalary,@CreatedBy)",
                new { Id = id, TenantId = tenantId, dto.EmployeeId, dto.Month, dto.Year, dto.BaseSalary, dto.Deductions, NetSalary = net, CreatedBy = createdBy });
            return id;
        }

        public async Task<List<PayrollDto>> GetPayrollsAsync(Guid tenantId, short year, byte? month)
        {
            using var conn = ctx.CreateConnection();
            return (await conn.QueryAsync<PayrollDto>(@"
            SELECT p.Id, e.Name AS EmployeeName, p.Month, p.Year,
                   p.BaseSalary, p.Deductions, p.NetSalary, p.PaidOn
            FROM Payrolls p
            INNER JOIN Employees e ON p.EmployeeId = e.Id
            WHERE p.TenantId=@TenantId AND p.Year=@Year
              AND (@Month IS NULL OR p.Month=@Month)
              AND p.IsDeleted=0
            ORDER BY p.Year DESC, p.Month DESC",
                new { TenantId = tenantId, Year = year, Month = month })).ToList();
        }

        public async Task MarkPayrollPaidAsync(Guid tenantId, Guid payrollId, Guid modifiedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            UPDATE Payrolls SET PaidOn=GETUTCDATE(), ModifiedOn=GETUTCDATE(), ModifiedBy=@ModifiedBy
            WHERE TenantId=@TenantId AND Id=@PayrollId AND IsDeleted=0",
                new { ModifiedBy = modifiedBy, TenantId = tenantId, PayrollId = payrollId });
        }
    }
}
