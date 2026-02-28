using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace TenantService.Application.DTOs.EmployeeDto
{
    public class CreateEmployeeDto
    {
        public string Name { get; set; } = default!;
        public byte RoleId { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public decimal? Salary { get; set; }
    }
    public class UpdateEmployeeDto
    {
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public decimal? Salary { get; set; }
    }

    public class EmployeeListDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string Role { get; set; } = default!;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; }
    }

    public class EmployeeDetailDto : EmployeeListDto
    {
        public decimal? Salary { get; set; }
        public DateTime CreatedOn { get; set; }
    }

    public class MarkAttendanceDto
    {
        public Guid EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public byte StatusId { get; set; }   // 1=Present 2=Absent 3=Leave
    }

    public class AttendanceDto
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; } = default!;
        public DateTime Date { get; set; }
        public string Status { get; set; } = default!;
    }

    public class CreatePayrollDto
    {
        public Guid EmployeeId { get; set; }
        public byte Month { get; set; }
        public short Year { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal Deductions { get; set; }
    }

    public class PayrollDto
    {
        public Guid Id { get; set; }
        public string EmployeeName { get; set; } = default!;
        public byte Month { get; set; }
        public short Year { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetSalary { get; set; }
        public DateTime? PaidOn { get; set; }
    }
}   