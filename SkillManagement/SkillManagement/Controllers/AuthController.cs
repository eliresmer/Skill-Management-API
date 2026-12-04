using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using SkillManagement.Models;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using System.Web.Http;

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
    public class AuthController : ApiController
    {
	private readonly SkillManagementDBContext db = new SkillManagementDBContext();

	// POST /api/auth/register
	[AllowAnonymous]
	[HttpPost]
	[Route("register")]
	public async Task<IHttpActionResult> Register(RegisterDto model)
	{
	    if (model == null || !ModelState.IsValid)
	    {
		return BadRequest("Username and password are required.");
	    }

	    var userManager = new UserManager<User>(new UserStore<User>(db));
	    userManager.PasswordValidator = new PasswordValidator { RequiredLength = 6 };

	    var user = new User(model.Username, model.Password, false);
	    IdentityResult result = await userManager.CreateAsync(user, model.Password);

	    if (!result.Succeeded)
	    {
		return BadRequest(string.Join(" ", result.Errors));
	    }

	    return Ok(new { user.Id, user.UserName });
	}

    }
}