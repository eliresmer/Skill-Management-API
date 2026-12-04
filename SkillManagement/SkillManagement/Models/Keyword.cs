using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SkillManagement.Models
{
    public class Keyword
    {
	[Key, StringLength(100)]
	[Display(Name = "Keyword")]
	public string Key { get; set; } = string.Empty;
	public List<Skill> Skills { get; set; } = new List<Skill>();  // many to many

	public Keyword() { }


	public Keyword(string key)
	{
	    this.Key = key;
	}
    }
}