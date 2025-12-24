using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiJwt.Models.Dtos;
using WebApiJwt.Models.Filters;
using WebApiJwt.Response;
using WebApiJwt.Services.Interfaces;

namespace WebApiJwt.Controllers;

[ApiController]
[Route("[controller]")]
public class TodoController : ControllerBase
{
    private readonly ITodoService _service;

    public TodoController(ITodoService service)
    {
        _service = service;
    }

    [HttpGet("get-todo")]
    public async Task<IActionResult> GetTodoAsync([FromQuery] TodoFilter filter)
    {
        var response = await _service.GetTodoAsync(filter);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPost("add-todo")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddTodoAsync([FromBody] TodoAddDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(CreateModelStateResponse<TodoDto>());

        var response = await _service.AddTodoAsync(dto);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPut("update-quote")]
    [Authorize(Roles = "Admin,Manager,Mentor")]
    public async Task<IActionResult> UpdateTodoAsync([FromBody] TodoDto dto)
    {
        var response = await _service.UpdateTodoAsync(dto);
        return StatusCode(response.StatusCode, response);
    }

    [HttpDelete("delete-quote")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteTodoAsync([FromQuery] int todoId)
    {
        var response = await _service.DeleteTodoAsync(todoId);
        return StatusCode(response.StatusCode, response);
    }

    [HttpGet("get-by-id-todo")]
    public async Task<IActionResult> GetTodoById([FromQuery] int todoId)
    {
        var response = await _service.GetTodoByIdAsync(todoId);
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
