using System.Net;
using Domain.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiJwt.Response;
using WebApiJwt.Services;

namespace WebApiJwt.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(CreateModelStateResponse<RegisterDto>());

        var response = await _accountService.Register(registerDto);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(CreateModelStateResponse<LoginDto>());

        var response = await _accountService.Login(loginDto);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPost("add-user-to-role")]
    public async Task<IActionResult> AddUserToRole([FromBody] UserRoleDto userRoleDto)
    {
        var response = await _accountService.AddOrRemoveUserFromRole(userRoleDto, false);
        return StatusCode(response.StatusCode, response);
    }

    [HttpDelete("delete-role-from-user")]
    public async Task<IActionResult> DeleteRoleFromUser([FromBody] UserRoleDto userRoleDto)
    {
        var response = await _accountService.AddOrRemoveUserFromRole(userRoleDto, true);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
        var response = await _accountService.ForgotPasswordTokenGenerator(dto);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
    {
        var response = await _accountService.ResetPassword(dto);
        return StatusCode(response.StatusCode, response);
    }

    private Response<T> CreateModelStateResponse<T>()
    {
        var errors = ModelState
            .SelectMany(x => x.Value!.Errors.Select(e => e.ErrorMessage))
            .ToList();

        return new Response<T>(HttpStatusCode.BadRequest, errors);
    }
}
