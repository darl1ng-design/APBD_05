using APBS_05.Data;
using APBS_05.DTO;
using APBS_05.Entities;

namespace APBS_05.Services;

using Microsoft.EntityFrameworkCore;
public class PcService : IPcService
{
    private readonly AppDbContext _context;

    public PcService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PcResponseDto>> GetAllAsync()
    {
        return await _context.Pcs
            .AsNoTracking()
            .Select(pc => new PcResponseDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            })
            .ToListAsync();
    }

    public async Task<PcWithComponentsResponseDto?> GetComponentsByPcIdAsync(int id)
    {
        return await _context.Pcs
            .AsNoTracking()
            .Where(pc => pc.Id == id)
            .Select(pc => new PcWithComponentsResponseDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock,
                Components = pc.PcComponents
                    .Select(pcComponent => new PcComponentResponseDto
                    {
                        Amount = pcComponent.Amount,
                        Component = new ComponentResponseDto
                        {
                            Code = pcComponent.Component.Code,
                            Name = pcComponent.Component.Name,
                            Description = pcComponent.Component.Description,
                            Manufacturer = new ManufacturerResponseDto
                            {
                                Id = pcComponent.Component.ComponentManufacturer.Id,
                                Abbreviation = pcComponent.Component.ComponentManufacturer.Abbreviation,
                                FullName = pcComponent.Component.ComponentManufacturer.FullName,
                                FoundationDate = pcComponent.Component.ComponentManufacturer.FoundationDate
                            },
                            Type = new ComponentTypeResponseDto
                            {
                                Id = pcComponent.Component.ComponentType.Id,
                                Abbreviation = pcComponent.Component.ComponentType.Abbreviation,
                                Name = pcComponent.Component.ComponentType.Name
                            }
                        }
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PcResponseDto> CreateAsync(PcRequestDto request)
    {
        var pc = new Pc
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };

        _context.Pcs.Add(pc);
        await _context.SaveChangesAsync();

        return MapToResponseDto(pc);
    }

    public async Task<PcResponseDto?> UpdateAsync(int id, PcRequestDto request)
    {
        var pc = await _context.Pcs.FirstOrDefaultAsync(x => x.Id == id);

        if (pc is null)
        {
            return null;
        }

        pc.Name = request.Name;
        pc.Weight = request.Weight;
        pc.Warranty = request.Warranty;
        pc.CreatedAt = request.CreatedAt;
        pc.Stock = request.Stock;

        await _context.SaveChangesAsync();

        return MapToResponseDto(pc);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pc = await _context.Pcs.FirstOrDefaultAsync(x => x.Id == id);

        if (pc is null)
        {
            return false;
        }

        _context.Pcs.Remove(pc);
        await _context.SaveChangesAsync();

        return true;
    }

    private static PcResponseDto MapToResponseDto(Pc pc)
    {
        return new PcResponseDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }
}