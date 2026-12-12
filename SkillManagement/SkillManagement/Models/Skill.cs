using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkillManagement.Models
{
    public class Skill
    {
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
	public int? SkillId { get; set; }
	[Required]
	public string SkillName { get; set; }

	[Required]
	public List<Keyword> Keywords { get; set; } = new List<Keyword>(); // many to many

	[Required]
	public string Description { get; set; } //one skill = one description

	[Required]
	public User User { get; set; } // one skill = one user

	public Skill() { }   // EF needs this to load skills from the database

	public Skill(string skillName, User user, string description, List<Keyword> keywords)
	{
	    this.SkillName = skillName;
	    this.User = user;
	    this.Description = description;
	    this.Keywords = keywords;
	}
    }
}