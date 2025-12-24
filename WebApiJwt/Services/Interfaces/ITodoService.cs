using Microsoft.AspNetCore.Mvc;
using WebApiJwt.Models.Dtos;
using WebApiJwt.Models.Filters;
using WebApiJwt.Response;
namespace WebApiJwt.Services.Interfaces;

public interface ITodoService
{
    public Task<Response<List<TodoDto>>> GetTodoAsync(TodoFilter filter);
    public Task<Response<TodoDto>> AddTodoAsync(TodoAddDto todoAddDto);
    public Task<Response<TodoDto>> UpdateTodoAsync(TodoDto todoDto);
    public Task<Response<string>> DeleteTodoAsync(int id);

    public Task<Response<TodoDto>> GetTodoByIdAsync(int id);
}