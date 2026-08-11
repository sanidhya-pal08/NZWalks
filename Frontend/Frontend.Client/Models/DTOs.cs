namespace Frontend.Client.Models;

public class RegionDTO
{
    public Guid Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string? ImageUrl { get; set; }
    public bool IsVisible { get; set; }
}

public class AddRegionRequestDTO
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string? ImageUrl { get; set; }
    public bool IsVisible { get; set; }
}

public class UpdateRegionRequestDTO
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string? ImageUrl { get; set; }
    public bool IsVisible { get; set; }
}

public class LoginRequestDTO
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}

public class RegisterRequestDTO
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string[] Roles { get; set; } = Array.Empty<string>();
}

public class LoginResponseDTO
{
    public string JwtToken { get; set; } = "";
}

public class ChangePasswordRequestDTO
{
    public string CurrentPassword { get; set; } = "";
    public string NewPassword { get; set; } = "";
}

public class UserSummaryDTO
{
    public string Id { get; set; } = "";
    public string UserName { get; set; } = "";
    public bool RequestedPromotion { get; set; }
}