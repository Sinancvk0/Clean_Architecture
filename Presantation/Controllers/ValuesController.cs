using Microsoft.AspNetCore.Mvc;

namespace Presantation.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public sealed class ValuesController : ControllerBase
	{
		[HttpGet]
		public IActionResult Get()
		{
			return Ok("İşlem Başarılı ");
		}
	}
}
