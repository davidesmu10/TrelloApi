using APIGestiónDeTareas__tipoTrello_.Model;
using TaskStatusModel = APIGestiónDeTareas__tipoTrello_.Model.TaskStatus;

namespace APIGestiónDeTareas__tipoTrello_.DTOs;

public record ProjectCreateDto(string Name, string? Description);
public record TaskCreateDto(int ProjectId, string Title, string? Description, TaskStatusModel Status, int? AssigneeId);
public record TaskUpdateStatusDto(TaskStatusModel Status, int? AssigneeId);
public record CommentCreateDto(int TaskItemId, string Body);
