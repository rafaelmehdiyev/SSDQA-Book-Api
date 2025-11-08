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
            var errors = new List<string>();

            try
            {
                var existingUser = await userManager.FindByEmailAsync(dto.Email);
                if (existingUser != null)
                {
                    return Results.BadRequest(new { errors = new[] { "Email is already registered" } });
                }
            }
            catch (InvalidOperationException)
            {
                return Results.BadRequest(new { errors = new[] { "Email is already registered. Database contains duplicates - please contact administrator." } });
            }

            errors = PasswordValidator.ValidatePasswordAllErrors(dto.Password);

            if (errors.Any())
            {
                return Results.BadRequest(new { errors });
            }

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
            SignInManager<ApplicationUser> signInManager,
            TokenService tokenService) =>
        {
            var user = await userManager.FindByEmailAsync(dto.Email);

            if (user == null)
            {
                return Results.Unauthorized();
            }

            if (await userManager.IsLockedOutAsync(user))
            {
                var lockoutEnd = await userManager.GetLockoutEndDateAsync(user);
                var remainingTime = lockoutEnd?.Subtract(DateTimeOffset.UtcNow);
                return Results.BadRequest(new 
                { 
                    errors = new[] { $"Account is locked due to multiple failed login attempts. Try again in {remainingTime?.Minutes ?? 0} minutes." } 
                });
            }

            if (!await userManager.CheckPasswordAsync(user, dto.Password))
            {
                await userManager.AccessFailedAsync(user);

                if (await userManager.IsLockedOutAsync(user))
                {
                    return Results.BadRequest(new 
                    { 
                        errors = new[] { "Account locked due to multiple failed login attempts. Try again in 15 minutes." } 
                    });
                }

                var failedAttempts = await userManager.GetAccessFailedCountAsync(user);
                var remainingAttempts = 5 - failedAttempts;

                return Results.BadRequest(new 
                { 
                    errors = new[] { $"Invalid credentials. {remainingAttempts} attempt(s) remaining before account lockout." } 
                });
            }

            await userManager.ResetAccessFailedCountAsync(user);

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
