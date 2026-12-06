using Microsoft.AspNet.Identity.EntityFramework;

using System.Data.Entity;

namespace SkillManagement.Models
{
    public class SkillManagementDBContext : IdentityDbContext<User>
    {
	public SkillManagementDBContext() : base("groupC_db")
	{
	    Database.SetInitializer(new MigrateDatabaseToLatestVersion<SkillManagementDBContext, SkillManagement.Migrations.Configuration>());
	    //Database.SetInitializer(new DBInitializer()); this cause some problems when I login by my new account, so I comment it out first.
	}

	//public DbSet<User> Users { get; set; }
	public DbSet<Skill> Skills { get; set; }
	public DbSet<Keyword> Keywords { get; set; }


    }
}