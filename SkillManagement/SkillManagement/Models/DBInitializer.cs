using System.Collections.Generic;
using System.Data.Entity;

namespace SkillManagement.Models
{
    public class DBInitializer : DropCreateDatabaseAlways<SkillManagementDBContext>
    {
	protected override void Seed(SkillManagementDBContext context)
	{
	
	    IList<Skill> skills = new List<Skill>();
	    IList<Keyword> keywords = new List<Keyword>();


	    User user1 = new User("User1", "abcedfg", false);
	    User user2 = new User("User2", "abcedfg", false);
	    User user3 = new User("User3", "abcedfg", false);
	    
	    List<Keyword> skill1Keywords = new List<Keyword>();
	    skill1Keywords.Add(new Keyword("Bicycles"));
	    skill1Keywords.Add(new Keyword("Mechanic"));
	    skills.Add(new Skill("Bicycle Mechanic", user1, "4 years experience in fixing up bicycles", skill1Keywords));

	    List<Keyword> skill2Keywords = new List<Keyword>();
	    skill2Keywords.Add(new Keyword("Language"));
	    skill2Keywords.Add(new Keyword("Mandarin"));
	    skills.Add(new Skill("Mandarin Language Tutor", user2, "I am looking to help people learn to speak Mandarin", skill2Keywords));

	    List<Keyword> skill3Keywords = new List<Keyword>();
	    skill3Keywords.Add(new Keyword("Electrician"));
	    skills.Add(new Skill("Electrician", user2, "I am an apprentice electrician", skill3Keywords));

	    context.Users.Add(user1);
	    context.Users.Add(user2);
	    context.Users.Add(user3);

	    context.Skills.AddRange(skills);

	    base.Seed(context);
	}
    }
}