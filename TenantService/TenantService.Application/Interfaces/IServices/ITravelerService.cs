using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TenantService.Application.DTOs.Common;
using TenantService.Application.DTOs.TravelerDto;

namespace TenantService.Application.Interfaces.IServices
{
    public interface ITravelerService
    {
        Task<GeneralResponseDto<List<TravelerListDto>>> GetAllAsync(Guid tenantId);
        Task<GeneralResponseDto<TravelerDetailDto>> GetByIdAsync(Guid tenantId, Guid id);
        Task<GeneralResponseDto<string>> CreateAsync(Guid tenantId, CreateTravelerDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> UpdateAsync(Guid tenantId, Guid id, UpdateTravelerDto dto, Guid modifiedBy);
        Task<GeneralResponseDto<string>> DeleteAsync(Guid tenantId, Guid id, Guid deletedBy);
        Task<GeneralResponseDto<string>> AddDocumentAsync(Guid tenantId, Guid travelerId, AddTravelerDocumentDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> RemoveDocumentAsync(Guid tenantId, Guid documentId, Guid deletedBy);
    }
}
