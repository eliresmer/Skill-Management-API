using System.Web.Http;

namespace SkillManagement
{
    public static class WebApiConfig
    {
	public static void Register(HttpConfiguration config)
	{
	    config.EnableCors();
	    config.MapHttpAttributeRoutes();

	    // HTTP verb picks the method
	    config.Routes.MapHttpRoute(
		    name: "DefaultApi",
		    routeTemplate: "api/{controller}/{id}",
		    defaults: new { id = RouteParameter.Optional });

	    // Force to JSON to override broswer XML default 
	    config.Formatters.Remove(config.Formatters.XmlFormatter);

	}
    }
}