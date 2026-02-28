using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenantService.Application.Interfaces.IRepositories
{
    using TenantService.Application.DTOs.EmployeeDto;
    public interface IEmployeeRepository
    {
        Task<List<EmployeeListDto>> GetAllAsync(Guid tenantId);
        Task<EmployeeDetailDto?> GetByIdAsync(Guid tenantId, Guid id);
        Task<Guid> CreateAsync(Guid tenantId, CreateEmployeeDto dto, Guid createdBy);
        Task UpdateAsync(Guid tenantId, Guid id, UpdateEmployeeDto dto, Guid modifiedBy);
        Task ToggleActiveAsync(Guid tenantId, Guid id, Guid modifiedBy);
        Task SoftDeleteAsync(Guid tenantId, Guid id, Guid deletedBy);

        // Attendance
        Task MarkAttendanceAsync(Guid tenantId, MarkAttendanceDto dto, Guid createdBy);
        Task<List<AttendanceDto>> GetAttendanceAsync(Guid tenantId, Guid employeeId, DateTime from, DateTime to);

        // Payroll
        Task<Guid> CreatePayrollAsync(Guid tenantId, CreatePayrollDto dto, Guid createdBy);
        Task<List<PayrollDto>> GetPayrollsAsync(Guid tenantId, short year, byte? month);
        Task MarkPayrollPaidAsync(Guid tenantId, Guid payrollId, Guid modifiedBy);
    }
}
