using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    [HttpGet]
    [Authorize] // Any authenticated user
    public IActionResult GetTasks() => Ok(TaskStore.Tasks);

    [HttpPost]
    [Authorize] // Any authenticated user
    public IActionResult CreateTask([FromBody] TaskItem task)
    {
        task.Id = TaskStore.IdCounter++;
        TaskStore.Tasks.Add(task);
        return Ok(task);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")] // Only Admin can update
    public IActionResult UpdateTask(int id, [FromBody] TaskItem updatedTask)
    {
        var task = TaskStore.Tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return NotFound("Task not found");

        task.Title = updatedTask.Title;
        return Ok(task);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")] // Only Admin can delete
    public IActionResult DeleteTask(int id)
    {
        var task = TaskStore.Tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return NotFound("Task not found");

        TaskStore.Tasks.Remove(task);
        return Ok("Task deleted");
    }
}
