using System.Net;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebApiJwt.Data;
using WebApiJwt.Models.Dtos;
using WebApiJwt.Models.Entity;
using WebApiJwt.Models.Filters;
using WebApiJwt.Response;
using WebApiJwt.Services.Interfaces;

namespace WebApiJwt.Services;

public class TodoService : ITodoService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public TodoService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Response<List<TodoDto>>> GetTodoAsync(TodoFilter filter)
    {
        IQueryable<Todo> query = _context.Todos;

        if (filter.Id.HasValue)
            query = query.Where(x => x.Id == filter.Id.Value);

        if (!string.IsNullOrWhiteSpace(filter.Title))
            query = query.Where(x => x.Title.Contains(filter.Title));

        if (filter.IsCompleted.HasValue)
            query = query.Where(x => x.IsCompleted == filter.IsCompleted.Value);

        var todos = await query.ToListAsync();
        var result = _mapper.Map<List<TodoDto>>(todos);

        return new Response<List<TodoDto>>(
            HttpStatusCode.OK,
            "Todo retrieved successfully!",
            result
        );
    }

    public async Task<Response<TodoDto>> AddTodoAsync(TodoAddDto dto)
    {
        var todo = _mapper.Map<Todo>(dto);

        _context.Todos.Add(todo);
        await _context.SaveChangesAsync();

        return new Response<TodoDto>(
            HttpStatusCode.Created,
            "Todo created successfully!",
            _mapper.Map<TodoDto>(todo)
        );
    }

    public async Task<Response<TodoDto>> UpdateTodoAsync(TodoDto dto)
    {
        var todo = await _context.Todos.FindAsync(dto.Id);

        if (todo == null)
            return new Response<TodoDto>(HttpStatusCode.NotFound, "Todo not found");

        todo.Title = dto.Title;
        todo.IsCompleted = dto.IsCompleted;
        todo.UserId = dto.UserId;

        await _context.SaveChangesAsync();

        return new Response<TodoDto>(
            HttpStatusCode.OK,
            "Todo updated successfully!",
            _mapper.Map<TodoDto>(todo)
        );
    }

    public async Task<Response<string>> DeleteTodoAsync(int id)
    {
        var todo = await _context.Todos.FindAsync(id);

        if (todo == null)
            return new Response<string>(HttpStatusCode.NotFound, "Todo not found");

        _context.Todos.Remove(todo);
        await _context.SaveChangesAsync();

        return new Response<string>(
            HttpStatusCode.OK,
            "Todo deleted successfully!"
        );
    }

    public async Task<Response<TodoDto>> GetTodoByIdAsync(int id)
    {
        var todo = await _context.Todos
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (todo == null)
            return new Response<TodoDto>(HttpStatusCode.NotFound, "Todo not found");

        return new Response<TodoDto>(
            HttpStatusCode.OK,
            "Todo retrieved successfully!",
            _mapper.Map<TodoDto>(todo)
        );
    }
}
