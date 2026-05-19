using Microsoft.AspNetCore.Identity;

namespace ICEWAVE.Models;

public class User : IdentityUser
{
    public string Nome { get; set; }
}
