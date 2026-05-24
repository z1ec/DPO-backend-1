using TaskManagerAPI.Models;
using TaskManagerAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<TaskService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// GET /api/tasks — получить все задачи
app.MapGet("/api/tasks", (TaskService taskService) =>
{
    var tasks = taskService.GetAll();
    return Results.Ok(tasks);
})
.WithName("GetAllTasks")
.WithTags("Tasks");

// GET /api/tasks/completed — получить выполненные задачи (доп. задание)
app.MapGet("/api/tasks/completed", (TaskService taskService) =>
{
    var tasks = taskService.GetAll();
    var completed = tasks.Where(t => t.IsCompleted).ToList();
    return Results.Ok(completed);
})
.WithName("GetCompletedTasks")
.WithTags("Tasks");

// GET /api/tasks/{id} — получить задачу по ID
app.MapGet("/api/tasks/{id}", (int id, TaskService taskService) =>
{
    var tasks = taskService.GetAll();
    var task = tasks.FirstOrDefault(t => t.Id == id);
    return task is not null ? Results.Ok(task) : Results.NotFound();
})
.WithName("GetTaskById")
.WithTags("Tasks");

// POST /api/tasks — создать задачу
app.MapPost("/api/tasks", (TaskCreateRequest request, TaskService taskService) =>
{
    var tasks = taskService.GetAll();
    var newTask = new TaskModel
    {
        Id = tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1,
        Title = request.Title,
        Description = request.Description,
        IsCompleted = false
    };
    tasks.Add(newTask);
    taskService.SaveAll(tasks);
    return Results.Created($"/api/tasks/{newTask.Id}", newTask);
})
.WithName("CreateTask")
.WithTags("Tasks");

// PUT /api/tasks/{id} — обновить задачу
app.MapPut("/api/tasks/{id}", (int id, TaskUpdateRequest request, TaskService taskService) =>
{
    var tasks = taskService.GetAll();
    var task = tasks.FirstOrDefault(t => t.Id == id);
    if (task is null)
        return Results.NotFound();

    task.Title = request.Title;
    task.Description = request.Description;
    task.IsCompleted = request.IsCompleted;
    taskService.SaveAll(tasks);
    return Results.Ok(task);
})
.WithName("UpdateTask")
.WithTags("Tasks");

// DELETE /api/tasks/{id} — удалить задачу
app.MapDelete("/api/tasks/{id}", (int id, TaskService taskService) =>
{
    var tasks = taskService.GetAll();
    var task = tasks.FirstOrDefault(t => t.Id == id);
    if (task is null)
        return Results.NotFound();

    tasks.Remove(task);
    taskService.SaveAll(tasks);
    return Results.NoContent();
})
.WithName("DeleteTask")
.WithTags("Tasks");

app.Run();
