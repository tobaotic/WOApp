using Microsoft.AspNetCore.Mvc;
using WOAPI.Interfaces;
using WOAPI.Models;

namespace WOAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class PoliciesController : ControllerBase
{
    private readonly IPolicyRepository _policyRepository;

    public PoliciesController(IPolicyRepository policyRepository)
    {
        _policyRepository = policyRepository;
    }






	/// <summary>
	/// Creates a new insurance policy.
	/// </summary>
	/// <param name="policy">The policy data transfer object containing information for the new policy.</param>
	/// <returns>
	/// A 201 Created response with the location of the new resource and the created policy object if successful.
	/// A 400 Bad Request response if the provided policy data is invalid or null.
	/// A 500 Internal Server Error response if an unexpected error occurs during processing.
	/// </returns>
	[HttpPost]
	public async Task<IActionResult> CreatePolicy([FromBody] Policy policy)
	{
		// 1. Check if the incoming object is null.
		if (policy == null)
		{
			return BadRequest(new ErrorResponse
			{
				Error = "The policy object cannot be null.",
				Code = "NO_POLICY"
			});
		}

		// 2. Validate the properties of the policy object.
		// A new policy should not have an ID set by the client. The database generates it.
		if (policy.Id != 0)
		{
			return BadRequest(new ErrorResponse
			{
				Error = "Policy ID must not be set for a new policy.",
				Code = "POLICY_ID_EXIST"
			});
		}

		if (policy.PartnerId <= 0)
		{
			return BadRequest(new ErrorResponse
			{
				Error = "Partner ID is not valid.",
				Code = "PARTNER_ID_NOT_VALID"
			});
		}

		if (string.IsNullOrWhiteSpace(policy.PolicyNumber))
		{
			return BadRequest(new ErrorResponse
			{
				Error = "PolicyNumber is required.",
				Code = "POLICIY_NUMBER_REQUIRED"
			}); 
		}

		if (policy.PolicyAmount <= 0)
		{
			return BadRequest(new ErrorResponse
			{
				Error = "PolicyAmount must be a positive value.",
				Code = "POLICIY_AMOUNT_WRONG"
			});
		}

		try
		{
			// 3. Call the repository to persist the new policy.
			var newPolicyId = await _policyRepository.CreatePolicy(policy);
			policy.Id = newPolicyId;

			// 4. Return a 201 Created status.
			return CreatedAtAction("GetPolicy", new { id = newPolicyId }, policy);
		}
		catch (Exception ex)
		{
			return StatusCode(500, new ErrorResponse
			{
				Error = "Internal server error occurred",
				Code = "INTERNAL_SERVER_ERROR"
			});
		}
	}



	/// <summary>
	/// Retrieves all policies associated with a specific partner.
	/// </summary>
	/// <param name="partnerId">The unique identifier of the partner whose policies are to be retrieved.</param>
	/// <returns>
	/// A 200 OK response with a list of policies. The list will be empty if the partner has no policies.
	/// A 400 Bad Request response if the provided partnerId is invalid.
	/// A 500 Internal Server Error response if an unexpected error occurs during data retrieval.
	/// </returns>
	[HttpGet("by-partner/{partnerId}")]
	public async Task<IActionResult> GetPoliciesByPartnerId(int partnerId)
	{
		// 1. Validate the input parameter.
		if (partnerId <= 0)
		{
			return BadRequest(new ErrorResponse
			{
				Error = "Partner ID must be a positive integer.",
				Code = "PARTNER_ID_WRONG"
			});
		}

		try
		{
			// 2. Retrieve data from the repository.
			var policies = await _policyRepository.GetPoliciesByPartnerId(partnerId);

			// 3. Ensure a non-null response is returned.
			return Ok(policies ?? new List<Policy>());
		}
		catch (Exception ex)
		{
			// 4. Return a generic server error to the client.
			return StatusCode(500, new ErrorResponse
			{
				Error = "Internal server error occurred",
				Code = "INTERNAL_SERVER_ERROR"
			});
		}
	}



	/// <summary>
	/// Retrieves a specific policy by its unique identifier.
	/// </summary>
	/// <param name="id">The unique identifier of the policy to retrieve.</param>
	/// <returns>
	/// A 200 OK response containing the policy object if found.
	/// A 404 Not Found response if a policy with the specified ID does not exist.
	/// A 400 Bad Request response if the provided ID is invalid (e.g., zero or negative).
	/// A 500 Internal Server Error response if an unexpected error occurs during data retrieval.
	/// </returns>
	[HttpGet("{id}", Name = "GetPolicy")]
	public async Task<IActionResult> GetPolicy(int id)
	{
		// 1. Validate the input parameter to fail fast on invalid requests.
		if (id <= 0)
		{
			return BadRequest(new ErrorResponse
			{
				Error = "Policy ID must be a positive integer.",
				Code = "POLICY_ID_WRONG"
			});
		}

		try
		{
			// Attempt to retrieve the policy from the data store.
			var policy = await _policyRepository.GetPolicyById(id);

			// Handle the case where the resource does not exist.
			if (policy == null)
			{
					return NotFound(new ErrorResponse
					{
						Error = $"No policy found with ID {id}.",
						Code = "NO_POLICY_ID"
					}); 
			}

			// Return the found policy with a 200 OK status.
			return Ok(policy);
		}
		catch (Exception ex)
		{
			// Log the exception for diagnostics (e.g., using a logging framework).
			// _logger.LogError(ex, "An error occurred while retrieving policy with ID {PolicyId}", id);

			// Return a generic 500 Internal Server Error to the client.
			return StatusCode(500, new ErrorResponse
			{
				Error = "Internal server error occurred",
				Code = "INTERNAL_SERVER_ERROR"
			});
		}
	}
}