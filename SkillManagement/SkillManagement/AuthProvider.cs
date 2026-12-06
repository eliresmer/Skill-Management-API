using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin.Security.OAuth;
using SkillManagement.Models;
using System.Threading.Tasks;

namespace SkillManagement
{
    public class AuthProvider : OAuthAuthorizationServerProvider
    {
	public override Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
	{
	    context.Validated();
	    return Task.CompletedTask;
	}

	public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
	{
	   
		using (var db = new SkillManagementDBContext())
		using (var userManager = ApplicationUserManager.Create(db))
		{
		    User user = await userManager.FindAsync(context.UserName, context.Password);

		    if (user == null)
		    {
			context.SetError("invalid_grant", "Wrong username or password.");
			return;
		    }

		    var identity = await userManager.CreateIdentityAsync(user, context.Options.AuthenticationType);
		    context.Validated(identity);
		}
	    
	    
	}
    }
}