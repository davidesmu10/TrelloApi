namespace APIGestiónDeTareas__tipoTrello_.Model
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public string FullName { get; set; } = default!;
        public ICollection<Role> Roles { get; set; } = new List<Role>();
        public ICollection<Project> ProjectsOwned { get; set; } = new List<Project>();
        public ICollection<TaskItem> TasksAssigned { get; set; } = new List<TaskItem>();
    }

    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!; // "Admin","Manager","Member"
        public ICollection<User> Users { get; set; } = new List<User>();
    }

    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public int OwnerId { get; set; }
        public User Owner { get; set; } = default!;
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }

    public enum TaskStatus { Todo, InProgress, Done }

    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public TaskStatus Status { get; set; } = TaskStatus.Todo;
        public int ProjectId { get; set; }
        public Project Project { get; set; } = default!;
        public int? AssigneeId { get; set; }
        public User? Assignee { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }

    public class Comment
    {
        public int Id { get; set; }
        public string Body { get; set; } = default!;
        public int TaskItemId { get; set; }
        public TaskItem TaskItem { get; set; } = default!;
        public int AuthorId { get; set; }
        public User Author { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
