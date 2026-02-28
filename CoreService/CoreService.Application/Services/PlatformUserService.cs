// File: CoreService.Application/Services/PlatformUserService.cs
using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using CoreService.Application.DTOs.PlatformUserDto;
using CoreService.Application.Interfaces.IRepositories;
using CoreService.Application.Interfaces.IServices;

namespace CoreService.Application.Services
{
    public class PlatformUserService(IPlatformUserRepository repository) : IPlatformUserService
    {
        private readonly IPlatformUserRepository _repository = repository;

        public async Task<GeneralResponseDto<List<PlatformUserListDto>>> GetAllPlatformUsersAsync()
        {
            var data = await _repository.GetAllPlatformUsersAsync();
            return GeneralResponseDto<List<PlatformUserListDto>>.Success(200, "Platform users fetched successfully", data);
        }

        public async Task<GeneralResponseDto<PlatformUserDetailDto>> GetPlatformUserByIdAsync(Guid userId)
        {
            var data = await _repository.GetPlatformUserByIdAsync(userId);
            if (data == null)
                return GeneralResponseDto<PlatformUserDetailDto>.Failure(404, "Platform user not found");
            return GeneralResponseDto<PlatformUserDetailDto>.Success(200, "Platform user fetched successfully", data);
        }

        public async Task<GeneralResponseDto<string>> CreatePlatformUserAsync(CreatePlatformUserDto dto, Guid createdBy)
        {
            var newId = await _repository.CreatePlatformUserAsync(dto, createdBy);
            return GeneralResponseDto<string>.Success(201, "Platform user created successfully", newId.ToString());
        }

        public async Task<GeneralResponseDto<string>> UpdatePlatformUserAsync(Guid userId, UpdatePlatformUserDto dto, Guid modifiedBy)
        {
            await _repository.UpdatePlatformUserAsync(userId, dto, modifiedBy);
            return GeneralResponseDto<string>.Success(200, "Platform user updated successfully");
        }

        public async Task<GeneralResponseDto<string>> TogglePlatformUserActiveAsync(Guid userId, Guid modifiedBy)
        {
            await _repository.TogglePlatformUserActiveAsync(userId, modifiedBy);
            return GeneralResponseDto<string>.Success(200, "Platform user active status toggled");
        }

        public async Task<GeneralResponseDto<string>> DeletePlatformUserAsync(Guid userId, Guid deletedBy)
        {
            await _repository.SoftDeletePlatformUserAsync(userId, deletedBy);
            return GeneralResponseDto<string>.Success(200, "Platform user deleted successfully");
        }
    }
}