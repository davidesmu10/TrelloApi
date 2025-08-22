using System.Text;
using APIGestiónDeTareas__tipoTrello_.DTOs;
using APIGestiónDeTareas__tipoTrello_.Model;
using BCrypt.Net;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TrelloApi;
using TrelloApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Sql")));

builder.Services.AddScoped<JwtService>();

// Configuración de JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
            )
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

// Rutas
app.MapPost("/auth/register", async (AppDbContext db, JwtService jwt, RegisterRequest req) =>
{
    if (await db.Users.AnyAsync(u => u.Email == req.Email)) return Results.Conflict("Email ya registrado.");
    var user = new User
    {
        Email = req.Email,
        FullName = req.FullName,
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
    };
    var member = await db.Roles.FirstOrDefaultAsync(r => r.Name == "Member") ?? new Role { Name = "Member" };
    user.Roles.Add(member);
    db.Users.Add(user);
    await db.SaveChangesAsync();

    var token = jwt.CreateToken(user, user.Roles.Select(r => r.Name));
    return Results.Ok(new AuthResponse(token, user.Email, user.FullName));
});

app.MapPost("/auth/login", async (AppDbContext db, JwtService jwt, LoginRequest req) =>
{
    var user = await db.Users.Include(u => u.Roles).FirstOrDefaultAsync(u => u.Email == req.Email);
    if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
        return Results.Unauthorized();

    var token = jwt.CreateToken(user, user.Roles.Select(r => r.Name));
    return Results.Ok(new AuthResponse(token, user.Email, user.FullName));
});

// Proyectos
app.MapPost("/projects", async (AppDbContext db, ProjectCreateDto dto, HttpContext ctx) =>
{
    var userId = int.Parse(ctx.User.FindFirst("sub")!.Value);
    var project = new Project { Name = dto.Name, Description = dto.Description, OwnerId = userId };
    db.Projects.Add(project);
    await db.SaveChangesAsync();
    return Results.Created($"/projects/{project.Id}", project);
}).RequireAuthorization();

app.MapGet("/projects", async (AppDbContext db, HttpContext ctx) =>
{
    var userId = int.Parse(ctx.User.FindFirst("sub")!.Value);
    var projects = await db.Projects.Where(p => p.OwnerId == userId)
        .Include(p => p.Tasks).ToListAsync();
    return Results.Ok(projects);
}).RequireAuthorization();

// Tareas
app.MapPost("/tasks", async (AppDbContext db, TaskCreateDto dto) =>
{
    if (!await db.Projects.AnyAsync(p => p.Id == dto.ProjectId))
        return Results.NotFound("Proyecto no existe.");

    var task = new TaskItem
    {
        ProjectId = dto.ProjectId,
        Title = dto.Title,
        Description = dto.Description,
        Status = dto.Status,
        AssigneeId = dto.AssigneeId
    };
    db.Tasks.Add(task);
    await db.SaveChangesAsync();
    return Results.Created($"/tasks/{task.Id}", task);
}).RequireAuthorization();

app.MapPatch("/tasks/{id}/status", async (AppDbContext db, int id, TaskUpdateStatusDto dto) =>
{
    var task = await db.Tasks.FindAsync(id);
    if (task is null) return Results.NotFound();
    task.Status = dto.Status;
    task.AssigneeId = dto.AssigneeId;
    await db.SaveChangesAsync();
    return Results.Ok(task);
}).RequireAuthorization();

// Comentarios
app.MapPost("/comments", async (AppDbContext db, CommentCreateDto dto, HttpContext ctx) =>
{
    var userId = int.Parse(ctx.User.FindFirst("sub")!.Value);
    if (!await db.Tasks.AnyAsync(t => t.Id == dto.TaskItemId)) return Results.NotFound("Tarea no existe.");
    var c = new Comment { TaskItemId = dto.TaskItemId, Body = dto.Body, AuthorId = userId };
    db.Comments.Add(c);
    await db.SaveChangesAsync();
    return Results.Created($"/comments/{c.Id}", c);
}).RequireAuthorization();

// Seed básico (roles)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    if (!db.Roles.Any())
    {
        db.Roles.AddRange(new Role { Name = "Admin" }, new Role { Name = "Manager" }, new Role { Name = "Member" });
        db.SaveChanges();
    }
}

app.Run();
