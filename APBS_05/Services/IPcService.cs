using APBS_05.DTO;

namespace APBS_05.Services;


public interface IPcService
{
    Task<List<PcResponseDto>> GetAllAsync();

    Task<PcWithComponentsResponseDto?> GetComponentsByPcIdAsync(int id);

    Task<PcResponseDto> CreateAsync(PcRequestDto request);

    Task<PcResponseDto?> UpdateAsync(int id, PcRequestDto request);

    Task<bool> DeleteAsync(int id);
}