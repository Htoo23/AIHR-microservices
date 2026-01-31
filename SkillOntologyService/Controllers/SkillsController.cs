using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillOntologyService.Data;
using SkillOntologyService.Models;

namespace SkillOntologyService.Controllers;

/// <summary>
/// A simple REST controller for managing skills and their synonyms. This API can be used
/// by other services (e.g. ResumeService, JobService, MatchingService) to obtain a
/// canonical skill list and resolve aliases.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SkillsController : ControllerBase
{
    private readonly SkillOntologyDbContext _db;

    public SkillsController(SkillOntologyDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Get all skills in the ontology.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Skill>>> GetSkills()
    {
        return await _db.Skills.ToListAsync();
    }

    /// <summary>
    /// Get a skill by its canonical name. Returns synonyms as part of the model.
    /// </summary>
    [HttpGet("{name}")]
    public async Task<ActionResult<Skill>> GetSkillByName(string name)
    {
        var skill = await _db.Skills.FirstOrDefaultAsync(s => s.Name.ToLower() == name.ToLower());
        if (skill == null)
        {
            return NotFound();
        }
        return skill;
    }

    /// <summary>
    /// Create a new skill. If a skill with the same name exists, it will be updated.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> UpsertSkill([FromBody] Skill skill)
    {
        if (string.IsNullOrWhiteSpace(skill.Name))
        {
            return BadRequest("Skill name is required.");
        }

        var existing = await _db.Skills.FirstOrDefaultAsync(s => s.Name.ToLower() == skill.Name.ToLower());
        if (existing != null)
        {
            existing.Synonyms = skill.Synonyms;
            _db.Skills.Update(existing);
        }
        else
        {
            _db.Skills.Add(skill);
        }
        await _db.SaveChangesAsync();
        return Ok(skill);
    }

    /// <summary>
    /// Delete a skill by name.
    /// </summary>
    [HttpDelete("{name}")]
    public async Task<IActionResult> DeleteSkill(string name)
    {
        var skill = await _db.Skills.FirstOrDefaultAsync(s => s.Name.ToLower() == name.ToLower());
        if (skill == null) return NotFound();
        _db.Skills.Remove(skill);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}