using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using SkillManagement.Models;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Remoting.Messaging;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace SkillManagement.Controllers
{
    
    public class RegisterDto
    {
	[Required]
	public string Username { get; set; }

	[Required]
	public string Password { get; set; }
    }

    [RoutePrefix("api/auth")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class AuthController : ApiController
    {
	private readonly SkillManagementDBContext db = new SkillManagementDBContext();

	// POST /api/auth/register
	[AllowAnonymous]
	[HttpPost]
	[Route("register")]
	[EnableCors(origins: "*", headers: "*", methods: "*")]
	public async Task<IHttpActionResult> Register(RegisterDto model)
	{
	    if (model == null || !ModelState.IsValid)
	    {
		return BadRequest("Username and password are required.");
	    }

	    var userManager = ApplicationUserManager.Create(db);

	    var user = new User { UserName = model.Username };
	    IdentityResult result = await userManager.CreateAsync(user, model.Password);

	    if (!result.Succeeded)
	    {
		return BadRequest(string.Join(" ", result.Errors));
	    }

	    return Ok(new { user.Id, user.UserName });
	}


    }
}