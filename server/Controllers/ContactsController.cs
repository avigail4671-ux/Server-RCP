using Microsoft.AspNetCore.Mvc;
using server.Data;
using server.Models;

namespace server.Controllers;

[ApiController]
[Route("[controller]")]
public class ContactsController : ControllerBase
{
    [HttpGet(Name = "GetContacts")]
    public ActionResult<IReadOnlyList<Contact>> Get()
    {
        return Ok(ContactsData.Items);
    }
}
