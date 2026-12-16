using SkillManagement.Models;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;
using WebGrease.Css.Extensions;

namespace SkillManagement.Controllers
{
    [Route("api/skills")]
    public class SkillsApiController : ApiController
    {
	private readonly SkillManagementDBContext db = new SkillManagementDBContext();

	// GET api/skills
	public IHttpActionResult GetSkills()
	{
	    var skills = db.Skills
		.Select(s => new
		{
		    s.SkillId,
		    s.SkillName,
		    s.Description,
		    s.User.UserName,
		    Keywords = s.Keywords.Select(k => k.Key)
		})
		.ToList();
	    return Ok(skills);
	}
	[Route("api/keywords")]
	public IHttpActionResult GetKeywords()
	{
	    var skills = db.Keywords
		.Select(k => new
		{
		    k.Key
		})
		.ToList();
	    return Ok(skills);
	}

	[Route("api/skills/getbykey")]
	[Route("api/skills/getbykey/{key}")]
	public IHttpActionResult GetSkillsByKeyword(string key = "")
	{
	    // select the keywords, get their key strings, then see if the key appears WITHIN each key string
	    var skills = db.Skills.Where(s => s.Keywords.Select(k => k.Key).Any(keystring => keystring.Contains(key))).Select(s => new
	    {
		s.SkillId,
		s.SkillName,
		s.Description,
		s.User.UserName,
		Keywords = s.Keywords.Select(k => k.Key)
	    })
		.ToList();
	  
	    
	    return Ok(skills);
	}

	[Route("api/skills/getbyuser/{user}")]
	public IHttpActionResult GetSkillsByUser(string user = "")
	{
	   
	    var skills = db.Skills.Where(s => s.User.UserName.ToLower().Equals(user.ToLower())).Select(s => new
	    {
		s.SkillId,
		s.SkillName,
		s.Description,
		s.User.UserName,
		Keywords = s.Keywords.Select(k => k.Key)
	    })
		.ToList();

	    return Ok(skills);
	}

	// GET api/SkillsApi/5
	[Route("api/skills/{id}")]
	public IHttpActionResult GetSkill(int id)
	{
	    var skill = db.Skills
		.Where(s => s.SkillId == id)
		.Select(s => new
		{
		    s.SkillId,
		    s.SkillName,
		    s.Description,
		    s.User.UserName,
		    Keywords = s.Keywords.Select(k => k.Key)
		})
		.FirstOrDefault();

	    if (skill == null) return NotFound();
	    return Ok(skill);
	}

	// POST api/Skills
	public IHttpActionResult PostSkill(SkillInput skillInput)
	{
	   
	    Skill skill = new Skill();
	    User user = db.Users.Where((u) => u.UserName.Equals(skillInput.Username)).First();
	    skill.SkillName = skillInput.SkillName;
	    skill.User = user;
	    skill.Description = skillInput.Description;
	    List<string> keywords = skillInput.Keywords.Split(',').ToList();

	    foreach (string key in keywords)
	    {
		Keyword keyword = new Keyword();
		keyword.Key = key;
		skill.Keywords.Add(keyword);
	    }

	    if (skill == null || !ModelState.IsValid)
		return BadRequest(ModelState);

	    db.Skills.Add(skill);
	    db.SaveChanges();

	    return Created("api/SkillsApi/" + skill.SkillId,
			   new { skill.SkillId, skill.SkillName });
	}

	// PUT api/Skills/5
	// update a skill, if it doesnt exist then return notfound
	public IHttpActionResult PutSkill(Skill skill)
	{
	    if (skill.SkillId == null || !ModelState.IsValid)
		return BadRequest(ModelState);

	    var matchingSkill = db.Skills
		.Include(s => s.Keywords)
		.Include(s => s.User)
		.FirstOrDefault(s => s.SkillId == skill.SkillId);
	    if (matchingSkill == null) return NotFound();

	    db.Skills.AddOrUpdate(skill);

	    db.SaveChanges();
	    return Ok(new { skill.SkillId, skill.SkillName });
	}

	// DELETE api/Skills/5
	[Route("api/skills/delete/{id}")]
	public IHttpActionResult DeleteSkill(int id)
	{
	    var skill = db.Skills.Find(id);
	    if (skill == null) return NotFound();

	    db.Skills.Remove(skill);
	    db.SaveChanges();
	    return Ok();
	}

	
	 private void AddKeywords(Skill skill, List<string> words)
	{
	    if (words == null) return;

	    var cleaned = words
		.Where(w => !string.IsNullOrWhiteSpace(w))
		.Select(w => w.Trim().ToLower())
		.Distinct();

	    foreach (var key in cleaned)
	    {
		var keyword = db.Keywords.Find(key) ?? new Keyword { Key = key };
		skill.Keywords.Add(keyword);
	    }
	}
	
	protected override void Dispose(bool disposing)
	{
	    if (disposing) db.Dispose();
	    base.Dispose(disposing);
	}
    }
}