using Microsoft.AspNetCore.Identity;

namespace IsabelCastadere.Infrastructure.Identity;

public sealed class AdminUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}