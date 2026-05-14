using APBD___06_EFC_Code_first_API.DTOs;
using APBD___06_EFC_Code_first_API.Exceptions;
using APBD___06_EFC_Code_first_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD___06_EFC_Code_first_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PCsController : Controller
{
    private readonly IDbService _dbService;
    public PCsController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllPcs()
    {
        try
        {
            var res = await _dbService.GetAllPcs();
            return Ok(res);
        }
        catch (NotFoundException e)
        {
            return NotFound();
            
        }
    }
    
    
    [Route("{id}/components")]
    [HttpGet]
    public async Task<IActionResult> GetPcsComponents(int id)
    {
        try
        {
            var res = await _dbService.GetPcsComponents(id);
            return Ok(res);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
            
        }
        
    }
    
    [HttpPost]
    public async Task<IActionResult> AddPc(AddPcDto pcDto)
    {
    
        await _dbService.AddPcAsync(pcDto);
        return Created();
        
    }
    [Route("{id}")]
    [HttpPut]
    public async Task<IActionResult> UpadtePc(int id,UpdatePcDto pcDto)
    {
        try
        {
            await _dbService.UpdatePcAsync(id,pcDto);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
            
        }
        
    }
    [Route("{id}")]
    [HttpDelete]
    public async Task<IActionResult> DeletePc(int id)
    {
        try
        {
            await _dbService.DeletePcAsync(id);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
            
        }
        
    }
    
}