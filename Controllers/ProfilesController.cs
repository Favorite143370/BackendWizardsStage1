using BackendWizardsStage1.Data;
using BackendWizardsStage1.Dtos;
using BackendWizardsStage1.Models;
using BackendWizardsStage1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;

namespace BackendWizardsStage1.Controllers
{
    [ApiController]
    [Route("api/profiles")]
    public class ProfilesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ProfileService _service;

        public ProfilesController(AppDbContext context)
        {
            _context = context;
            _service = new ProfileService();
        }

        // ✅ POST /api/profiles
        [HttpPost]
        public async Task<IActionResult> CreateProfile(CreateProfileDto dto)
        {
            // ❌ 400 - Missing name
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new
                {
                    status = "error",
                    message = "Name is required"
                });
            }

            var name = dto.Name.ToLower();

            // ✅ IDEMPOTENCY (no duplicates)
            var existing = await _context.Profiles
                .FirstOrDefaultAsync(x => x.Name == name);

            if (existing != null)
            {
                return Ok(new
                {
                    status = "success",
                    message = "Profile already exists",
                    data = existing
                });
            }

            try
            {
                // 🔥 CALL APIs
                var genderData = await _service.GetGenderData(name);
                var ageData = await _service.GetAgeData(name);
                var countryData = await _service.GetCountryData(name);

                // ❌ 502 Genderize
                if (genderData["gender"] == null || (int?)genderData["count"] == 0)
                {
                    return StatusCode(502, new
                    {
                        status = "error",
                        message = "Genderize returned an invalid response"
                    });
                }

                // ❌ 502 Agify
                if (ageData["age"] == null)
                {
                    return StatusCode(502, new
                    {
                        status = "error",
                        message = "Agify returned an invalid response"
                    });
                }

                // ❌ 502 Nationalize
                var countries = countryData["country"];

                if (countries == null || !countries.Any())
                {
                    return StatusCode(502, new
                    {
                        status = "error",
                        message = "Nationalize returned an invalid response"
                    });
                }


                // ✅ pick highest probability
                var country = countries
                    .OrderByDescending(c => c["probability"]?.Value<double>() ?? 0)
                    .First();

                // 🧠 AGE GROUP LOGIC
                int age = ageData["age"]?.Value<int>() ?? 0;
                string ageGroup =
                    age <= 12 ? "child" :
                    age <= 19 ? "teenager" :
                    age <= 59 ? "adult" : "senior";

                // 🧱 CREATE PROFILE
                var profile = new Profile
                {
                    Id = Guid.NewGuid(),
                    Name = name,

                    Gender = genderData["gender"]?.ToString() ?? "",

                    Gender_Probability = genderData["probability"]?.Value<double>() ?? 0,

                    Sample_Size = genderData["count"]?.Value<int>() ?? 0,

                    Age = age,

                    Age_Group = ageGroup,

                    Country_Id = country["country_id"]?.ToString() ?? "",

                    Country_Probability = country["probability"]?.Value<double>() ?? 0,

                    Created_At = DateTime.UtcNow
                };

                _context.Profiles.Add(profile);
                await _context.SaveChangesAsync();

                // ✅ SUCCESS RESPONSE
                return StatusCode(201, new
                {
                    status = "success",
                    data = profile
                });
            }
            catch
            {
                // ❌ 500 fallback
                return StatusCode(500, new
                {
                    status = "error",
                    message = "An unexpected error occurred"
                });
            }
        }

        // ✅ GET /api/profiles/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var profile = await _context.Profiles.FindAsync(id);

            if (profile == null)
            {
                return NotFound(new
                {
                    status = "error",
                    message = "Profile not found"
                });
            }

            return Ok(new
            {
                status = "success",
                data = profile
            });
        }

        // ✅ GET /api/profiles
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? gender,
            [FromQuery] string? country_id,
            [FromQuery] string? age_group)
        {
            var query = _context.Profiles.AsQueryable();

            if (!string.IsNullOrEmpty(gender))
                query = query.Where(x => x.Gender.ToLower() == gender.ToLower());

            if (!string.IsNullOrEmpty(country_id))
                query = query.Where(x => x.Country_Id.ToLower() == country_id.ToLower());

            if (!string.IsNullOrEmpty(age_group))
                query = query.Where(x => x.Age_Group.ToLower() == age_group.ToLower());

            var result = await query.ToListAsync();

            return Ok(new
            {
                status = "success",
                count = result.Count,
                data = result.Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Gender,
                    x.Age,
                    x.Age_Group,
                    x.Country_Id
                })
            });
        }

        // ✅ DELETE /api/profiles/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var profile = await _context.Profiles.FindAsync(id);

            if (profile == null)
            {
                return NotFound(new
                {
                    status = "error",
                    message = "Profile not found"
                });
            }

            _context.Profiles.Remove(profile);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}