using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TenantService.Application.DTOs.Common;
using TenantService.Application.DTOs.EmployeeDto;

namespace TenantService.Application.Interfaces.IServices
{
    public interface IEmployeeService
    {
        Task<GeneralResponseDto<List<EmployeeListDto>>> GetAllAsync(Guid tenantId);
        Task<GeneralResponseDto<EmployeeDetailDto>> GetByIdAsync(Guid tenantId, Guid id);
        Task<GeneralResponseDto<string>> CreateAsync(Guid tenantId, CreateEmployeeDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> UpdateAsync(Guid tenantId, Guid id, UpdateEmployeeDto dto, Guid modifiedBy);
        Task<GeneralResponseDto<string>> ToggleActiveAsync(Guid tenantId, Guid id, Guid modifiedBy);
        Task<GeneralResponseDto<string>> DeleteAsync(Guid tenantId, Guid id, Guid deletedBy);
        Task<GeneralResponseDto<string>> MarkAttendanceAsync(Guid tenantId, MarkAttendanceDto dto, Guid createdBy);
        Task<GeneralResponseDto<List<AttendanceDto>>> GetAttendanceAsync(Guid tenantId, Guid employeeId, DateTime from, DateTime to);
        Task<GeneralResponseDto<string>> CreatePayrollAsync(Guid tenantId, CreatePayrollDto dto, Guid createdBy);
        Task<GeneralResponseDto<List<PayrollDto>>> GetPayrollsAsync(Guid tenantId, short year, byte? month);
        Task<GeneralResponseDto<string>> MarkPayrollPaidAsync(Guid tenantId, Guid payrollId, Guid modifiedBy);
    }
}
