
using Microsoft.AspNetCore.Mvc;
using WOAPI.DTOs;
using WOAPI.Helpers;
using WOAPI.Interfaces;
using WOAPI.Models;

namespace WOAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class PartnerController : ControllerBase
{
    private readonly IPartnerRepository _partnerRepository;

    public PartnerController(IPartnerRepository partnerRepository)
    {
        _partnerRepository = partnerRepository;
    }




    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll()
    {
        var partners = await _partnerRepository.GetAllPartnersDto();
        return Ok(partners);
    }



    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var partner = await _partnerRepository.GetPartnerByIdWebDto(id);
        if (partner == null)
        {
            return NotFound();
        }
        return Ok(partner);
    }



	[HttpPost]
	public async Task<IActionResult> CreatePartner([FromBody] Partner partner)
	{
		if (partner == null)
		{
			return BadRequest(new ErrorResponse
			{
				Error = "Partner data is required",
				Code = "PARTNER_DATA_MISSING"
			}); 
		}

		

		// Check if ExternalCode is unique
		if (!string.IsNullOrWhiteSpace(partner.ExternalCode))
		{
			var isUnique = await _partnerRepository.IsExternalCodeUnique(partner.ExternalCode);
			if (!isUnique)
			{
				return BadRequest(new ErrorResponse
				{
					Error = $"External code '{partner.ExternalCode}' already exists",
					Code = "EXTERNAL_CODE_EXISTS"
				});
			}
		}

		// Check all parameters in partner
		string errorInPartner = PartnerCheck.IsPartnerValidBeforeSaveAsync(partner);

		if (!string.IsNullOrEmpty(errorInPartner)) {
			return BadRequest(new ErrorResponse
			{
				Error = errorInPartner,
				Code = "ERR_IN_NEW_PARTNER"
			});
		}

		// save partner
		var newPartnerId = await _partnerRepository.CreatePartner(partner);
		partner.Id = newPartnerId;

		if (newPartnerId > 0) {
			return CreatedAtAction(nameof(GetById), new { id = newPartnerId }, partner);
		} else {
			return StatusCode(500, new ErrorResponse
			{
				Error = "Internal server error occurred",
				Code = "INTERNAL_SERVER_ERROR"
			});
		}		
	}
}