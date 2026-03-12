namespace TenantService.Application.Services
{
    using TenantService.Application.DTOs.Common;
    using TenantService.Application.DTOs.EmployeeDto;
    using TenantService.Application.Interfaces.IRepositories;
    using TenantService.Application.Interfaces.IServices;
    public class EmployeeService(IEmployeeRepository repository) : IEmployeeService
    {
        private readonly IEmployeeRepository _repo = repository;

        public async Task<GeneralResponseDto<List<EmployeeListDto>>> GetAllAsync(Guid tenantId)
        {
            var data = await _repo.GetAllAsync(tenantId);
            return GeneralResponseDto<List<EmployeeListDto>>.Ok(200, "Employees fetched", data);
        }

        public async Task<GeneralResponseDto<EmployeeDetailDto>> GetByIdAsync(Guid tenantId, Guid id)
        {
            var data = await _repo.GetByIdAsync(tenantId, id);
            if (data == null) return GeneralResponseDto<EmployeeDetailDto>.Failure(404, "Employee not found");
            return GeneralResponseDto<EmployeeDetailDto>.Ok(200, "Employee fetched", data);
        }

        public async Task<GeneralResponseDto<string>> CreateAsync(Guid tenantId, CreateEmployeeDto dto, Guid createdBy)
        {
            var id = await _repo.CreateAsync(tenantId, dto, createdBy);
            return GeneralResponseDto<string>.Ok(201, "Employee created", id.ToString());
        }

        public async Task<GeneralResponseDto<string>> UpdateAsync(Guid tenantId, Guid id, UpdateEmployeeDto dto, Guid modifiedBy)
        {
            await _repo.UpdateAsync(tenantId, id, dto, modifiedBy);
            return GeneralResponseDto<string>.Ok(200, "Employee updated");
        }

        public async Task<GeneralResponseDto<string>> ToggleActiveAsync(Guid tenantId, Guid id, Guid modifiedBy)
        {
            await _repo.ToggleActiveAsync(tenantId, id, modifiedBy);
            return GeneralResponseDto<string>.Ok(200, "Employee status toggled");
        }

        public async Task<GeneralResponseDto<string>> DeleteAsync(Guid tenantId, Guid id, Guid deletedBy)
        {
            await _repo.SoftDeleteAsync(tenantId, id, deletedBy);
            return GeneralResponseDto<string>.Ok(200, "Employee deleted");
        }

        public async Task<GeneralResponseDto<string>> MarkAttendanceAsync(Guid tenantId, MarkAttendanceDto dto, Guid createdBy)
        {
            await _repo.MarkAttendanceAsync(tenantId, dto, createdBy);
            return GeneralResponseDto<string>.Ok(200, "Attendance marked");
        }

        public async Task<GeneralResponseDto<List<AttendanceDto>>> GetAttendanceAsync(Guid tenantId, Guid employeeId, DateTime from, DateTime to)
        {
            var data = await _repo.GetAttendanceAsync(tenantId, employeeId, from, to);
            return GeneralResponseDto<List<AttendanceDto>>.Ok(200, "Attendance fetched", data);
        }

        public async Task<GeneralResponseDto<string>> CreatePayrollAsync(Guid tenantId, CreatePayrollDto dto, Guid createdBy)
        {
            var id = await _repo.CreatePayrollAsync(tenantId, dto, createdBy);
            return GeneralResponseDto<string>.Ok(201, "Payroll created", id.ToString());
        }

        public async Task<GeneralResponseDto<List<PayrollDto>>> GetPayrollsAsync(Guid tenantId, short year, byte? month)
        {
            var data = await _repo.GetPayrollsAsync(tenantId, year, month);
            return GeneralResponseDto<List<PayrollDto>>.Ok(200, "Payrolls fetched", data);
        }

        public async Task<GeneralResponseDto<string>> MarkPayrollPaidAsync(Guid tenantId, Guid payrollId, Guid modifiedBy)
        {
            await _repo.MarkPayrollPaidAsync(tenantId, payrollId, modifiedBy);
            return GeneralResponseDto<string>.Ok(200, "Payroll marked as paid");
        }
    }
}