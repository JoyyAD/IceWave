using ICEWAVE.Data;

namespace ICEWAVE.Services;

public class AuthService
{
    private readonly AppDbContext _ctx;

    public AuthService(AppDbContext ctx)
    {
        _ctx = ctx;
    }
}
