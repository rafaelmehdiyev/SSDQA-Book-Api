namespace BookApi.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Authentication");

        group.MapPost("/register", async (
            RegisterDto dto,
            UserManager<ApplicationUser> userManager) =>
        {
            var user = new ApplicationUser
            {
                UserName = dto.UserName ?? dto.Email,
                Email = dto.Email
            };

            var result = await userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
            {
                return Results.BadRequest(new { errors = result.Errors.Select(e => e.Description) });
            }

            return Results.Ok(new { message = "User registered successfully", email = user.Email });
        })
        .WithName("Register");

        group.MapPost("/login", async (
            LoginDto dto,
            UserManager<ApplicationUser> userManager,
            TokenService tokenService) =>
        {
            var user = await userManager.FindByEmailAsync(dto.Email);

            if (user == null || !await userManager.CheckPasswordAsync(user, dto.Password))
            {
                return Results.Unauthorized();
            }

            var token = tokenService.GenerateToken(user);
            var expiresAt = DateTime.UtcNow.AddMinutes(60);

            return Results.Ok(new AuthResponseDto
            {
                Token = token,
                Email = user.Email!,
                ExpiresAt = expiresAt
            });
        })
        .WithName("Login");
    }
}
