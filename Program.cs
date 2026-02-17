using MediatR;
using TestGadith.Commands;
using TestGadith.Database;
using TestGadith.Queries;
using TestGadith.DTOs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

builder.Services.AddSingleton<IMongoDbContext, MongoDbContext>();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/projects", async (CreateProjectCommand command, IMediator mediator) =>
{
    var project = await mediator.Send(command);
    var dto = ProjectDto.FromProject(project);
    return Results.Created($"/projects/{project.Id}", new 
    { 
        message = $"Project created successfully. ID: {project.Id}",
        success = true,
        data = dto 
    });
})
.WithName("CreateProject")
.WithOpenApi();

app.MapGet("/projects", async (IMediator mediator) =>
{
    var projects = await mediator.Send(new GetAllProjectsQuery());
    var dtos = projects.Select(ProjectDto.FromProject).ToList();
    return Results.Ok(new 
    { 
        message = $"Found {projects.Count} projects",
        success = true,
        data = dtos 
    });
})
.WithName("GetAllProjects")
.WithOpenApi();

app.MapGet("/projects/{id}", async (string id, IMediator mediator) =>
{
    var project = await mediator.Send(new GetProjectByIdQuery(id));
    if (project is null)
        return Results.NotFound(new { message = $"Project not found. ID: {id}", success = false });
    
    var dto = ProjectDto.FromProject(project);
    return Results.Ok(new { message = $"Project found. ID: {id}", success = true, data = dto });
})
.WithName("GetProjectById")
.WithOpenApi();

app.MapPut("/projects/{id}", async (string id, UpdateProjectCommand command, IMediator mediator) =>
{
    if (id != command.Id)
        return Results.BadRequest(new { message = "ID mismatch between route and request body", success = false });

    var project = await mediator.Send(command);
    if (project is null)
        return Results.NotFound(new { message = $"Project not found for update. ID: {id}", success = false });
    
    var dto = ProjectDto.FromProject(project);
    return Results.Ok(new { message = $"Project updated successfully. ID: {id}", success = true, data = dto });
})
.WithName("UpdateProject")
.WithOpenApi();

app.MapDelete("/projects/{id}", async (string id, IMediator mediator) =>
{
    var deleted = await mediator.Send(new DeleteProjectCommand(id));
    return deleted 
        ? Results.Ok(new { message = $"Project deleted successfully. ID: {id}", success = true })
        : Results.NotFound(new { message = $"Project not found for deletion. ID: {id}", success = false });
})
.WithName("DeleteProject")
.WithOpenApi();

app.Run();
