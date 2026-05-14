using APBD___06_EFC_Code_first_API.DTOs;
using APBD___06_EFC_Code_first_API.Entities;

namespace APBD___06_EFC_Code_first_API.Services;

public interface IDbService
{
 
    Task<IEnumerable<PcsComponentsDto>> GetPcsComponents(int id);
    Task AddPcAsync(AddPcDto pcDto);
    Task UpdatePcAsync(int id,UpdatePcDto pcDto);
    Task DeletePcAsync(int id);
    Task<IEnumerable<GetPcDto>>GetAllPcs();

}