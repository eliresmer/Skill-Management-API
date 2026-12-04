using Microsoft.Owin;
using Microsoft.Owin.Cors;
using Microsoft.Owin.Security.OAuth;
using Owin;
using System;
using System.Threading.Tasks;
using System.Web.Cors;
using System.Web.Http.Cors;

[assembly: OwinStartup(typeof(SkillManagement.Startup))]

namespace SkillManagement
{
    public class Startup
    {
	public void Configuration(IAppBuilder app)
	{
	    //CORS(instead of[EnableCors] in controller)
	    var corsPolicy = new CorsPolicy
	    {
		AllowAnyHeader = true,
		AllowAnyMethod = true
	    };
	    corsPolicy.Origins.Add("http://localhost");

	    app.UseCors(new CorsOptions
	    {
		PolicyProvider = new CorsPolicyProvider
		{
		    PolicyResolver = context => Task.FromResult(corsPolicy)
		}
	    });


	    app.UseOAuthAuthorizationServer(new OAuthAuthorizationServerOptions
	    {
		TokenEndpointPath = new PathString("/token"),
		AccessTokenExpireTimeSpan = TimeSpan.FromHours(1),
		AllowInsecureHttp = true,   //just for testing, should be false 
		Provider = new AuthProvider()
	    });

	    
	    app.UseOAuthBearerAuthentication(new OAuthBearerAuthenticationOptions());
	}
    }
}