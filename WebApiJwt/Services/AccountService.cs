using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using Domain.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using MimeKit.Text;
using WebApiJwt.Data;
using WebApiJwt.Response;

namespace WebApiJwt.Services;

public class AccountService : IAccountService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;
    private readonly IEmailService _emailService;

    public AccountService(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration,
        IEmailService emailService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
        _emailService = emailService;
    }

    public async Task<Response<RegisterDto>> Register(RegisterDto model)
    {
        var user = new IdentityUser
        {
            UserName = model.Username,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
            return new Response<RegisterDto>(
                HttpStatusCode.BadRequest,
                string.Join("; ", result.Errors.Select(e => e.Description))
            );

        return new Response<RegisterDto>(model);
    }

    public async Task<Response<string>> Login(LoginDto login)
    {
        var user = await _userManager.FindByNameAsync(login.Username);
        if (user == null)
            return new Response<string>(HttpStatusCode.BadRequest, "login or password is incorrect");

        var validPassword = await _userManager.CheckPasswordAsync(user, login.Password);
        if (!validPassword)
            return new Response<string>(HttpStatusCode.BadRequest, "login or password is incorrect");

        var token = await GenerateJwtToken(user);
        return new Response<string>(token);
    }

    public async Task<Response<string>> AddOrRemoveUserFromRole(UserRoleDto dto, bool delete = false)
    {
        var user = await _userManager.FindByIdAsync(dto.UserId);
        var role = await _roleManager.FindByIdAsync(dto.RoleId);

        if (user == null || role == null)
            return new Response<string>(HttpStatusCode.BadRequest, "user or role not found");

        if (delete)
        {
            await _userManager.RemoveFromRoleAsync(user, role.Name!);
            return new Response<string>(HttpStatusCode.OK, "removed");
        }

        if (await _userManager.IsInRoleAsync(user, role.Name!))
            return new Response<string>(HttpStatusCode.BadRequest, "Role exists");

        await _userManager.AddToRoleAsync(user, role.Name!);
        return new Response<string>(HttpStatusCode.OK, "done");
    }

    public async Task<Response<string>> ChangePassword(ChangePasswordDto dto, string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return new Response<string>(HttpStatusCode.BadRequest, "user not found");

        if (!await _userManager.CheckPasswordAsync(user, dto.OldPassword))
            return new Response<string>(HttpStatusCode.BadRequest, "password is incorrect");

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, dto.Password);

        return result.Succeeded
            ? new Response<string>(HttpStatusCode.OK, "success")
            : new Response<string>(HttpStatusCode.BadRequest, "could not reset your password");
    }

    public async Task<Response<string>> ForgotPasswordTokenGenerator(ForgotPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            return new Response<string>(HttpStatusCode.BadRequest, "not found");

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        var body = $"""
            <h2>Password reset</h2>
            <p><b>Email:</b> {dto.Email}</p>
            <p><b>Token:</b> {token}</p>
            <p>Paste this into Swagger → ResetPassword</p>
        """;

        _emailService.SendEmail(
            new MessageDto(new[] { dto.Email }, "Reset password", body),
            TextFormat.Html
        );

        return new Response<string>(HttpStatusCode.OK, "reset password has been sent");
    }

    public async Task<Response<string>> ResetPassword(ResetPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            return new Response<string>(HttpStatusCode.BadRequest, "user not found");

        var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.Password);

        return result.Succeeded
            ? new Response<string>(HttpStatusCode.OK, "success")
            : new Response<string>(HttpStatusCode.BadRequest, "please try again");
    }

    // ================= JWT =================

    private async Task<string> GenerateJwtToken(IdentityUser user)
    {
        var key = Encoding.UTF8.GetBytes(_configuration["JWT:Key"]!);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Name, user.UserName!),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.NameId, user.Id)
        };

        var roles = await _userManager.GetRolesAsync(user);
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var token = new JwtSecurityToken(
            issuer: _configuration["JWT:Issuer"],
            audience: _configuration["JWT:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256
            )
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
