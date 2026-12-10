using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using SkillManagement.Models;

namespace SkillManagement
{
    // UserManager
    public class ApplicationUserManager : UserManager<User>
    {
	public ApplicationUserManager(IUserStore<User> store) : base(store)
	{
	    // username validate
	    UserValidator = new UserValidator<User>(this)
	    {
		AllowOnlyAlphanumericUserNames = false,
		RequireUniqueEmail = false  //we dont take email yet
	    };

	    // password validate, we could change the password policy here, for now we just require 6 characters
	    PasswordValidator = new PasswordValidator
	    {
		RequiredLength = 6,
		RequireNonLetterOrDigit = false,
		RequireDigit = false,
		RequireLowercase = false,
		RequireUppercase = false
	    };
	}

	// ApplicationUserManager.Create(db)
	public static ApplicationUserManager Create(SkillManagementDBContext db)
	{
	    return new ApplicationUserManager(new UserStore<User>(db));
	}
    }
}