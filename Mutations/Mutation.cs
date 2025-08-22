using System.Security.Authentication;
using System.Security.Claims;
using FirebaseAdmin.Auth;
using FirebaseAdminAuthentication.DependencyInjection.Models;
using HotChocolate.Authorization;
using Microsoft.EntityFrameworkCore;
using UserTasks.GraphQL.Entities;
using UserTasks.GraphQL.Persistence;

namespace UserTasks.GraphQL.Mutations;


[MutationType]
public class Mutation
{
    [Authorize]
    public async Task<UserEntity> RegisterUserAsync(
        AppDbContext dbContext,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = claimsPrincipal.FindFirstValue(FirebaseUserClaimType.ID) ?? throw new AuthenticationException("Unknown user");
        if (userId is null) throw new Exception("User substitution attempt");
        var user = await dbContext.Users.FindAsync(userId);
        if (user != null) return user;
        var resolvedUsername = claimsPrincipal.FindFirstValue(FirebaseUserClaimType.USERNAME) ?? "Unknown";
        var resolvedEmail = claimsPrincipal.FindFirstValue(FirebaseUserClaimType.EMAIL) ?? "unknown@example.com";
        var resolvedRole = "User";

        user = new UserEntity(
            resolvedEmail,
            resolvedUsername,
            resolvedRole,
            userId);
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();
        return user;
    }
    [Authorize]
    public async Task<TaskEntity> CreateTask(
        AppDbContext dbContext,
        [Service] IHttpContextAccessor httpContextAccessor,
        ClaimsPrincipal claimsPrincipal,
        CreateTaskInput input)
    {
        var assignee = httpContextAccessor.HttpContext!.User;
        var userId = assignee.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        /*var userId = claimsPrincipal
            .FindFirstValue(FirebaseUserClaimType.ID) ?? throw new AuthenticationException("Unknown user");*/
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.IdentityId == userId);
        if (user is null) throw new Exception("User not found, please register");
        var task = new TaskEntity
        {
            Title = input.Title,
            Description = input.Description,
            Status = input.Status ?? "Pending",
            CreatedAt = DateTime.UtcNow,
            CreatedById = user.Id,
        };
        await dbContext.Tasks.AddAsync(task);
        await dbContext.SaveChangesAsync();
        return task;
    }
    [Authorize]
    public async Task<TaskEntity> UpdateTask(
        AppDbContext dbContext,
        [Service] IHttpContextAccessor httpContextAccessor,
        string id,
        UpdateTaskInput input)
    {
        var assignee = httpContextAccessor.HttpContext!.User;
        var userId = assignee.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = assignee.FindFirst(ClaimTypes.Role)?.Value;
        
        /*var userId = claimsPrincipal
            .FindFirstValue(FirebaseUserClaimType.ID) ?? throw new AuthenticationException("Unknown user");*/
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.IdentityId == userId);
        if (user is null) throw new Exception("User not found, please register");
        
        var task = await dbContext.Tasks.FindAsync(id);
        if (task == null) throw new GraphQLException("Task not found.");
        if (role != "Administrator" && task.CreatedById != user.Id)
            throw new GraphQLException("You do not have permission to update this task.");

        task.Title = input.Title ?? task.Title;
        task.Description = input.Description ?? task.Description;
        task.Status = input.Status ?? task.Status;
        await dbContext.SaveChangesAsync();
        return task;
    }
    [Authorize]
    public async Task<bool> DeleteTask(
        AppDbContext dbContext,
        [Service] IHttpContextAccessor httpContextAccessor,
        string id)
    {
        var assignee = httpContextAccessor.HttpContext!.User;
        var userId = assignee.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = assignee.FindFirst(ClaimTypes.Role)?.Value;

        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.IdentityId == userId);
        if (user is null) throw new Exception("User not found, please register");
        
        var task = await dbContext.Tasks.FindAsync(id);
        if (task == null) throw new GraphQLException("Task not found.");
        if (role != "Administrator" && task.CreatedById != user.Id)
            throw new GraphQLException("You do not have permission to delete this task.");

        dbContext.Tasks.Remove(task);
        await dbContext.SaveChangesAsync();
        return true;
    }

    [Authorize(Roles = ["Administrator"])]
    public async Task<TaskEntity> AssignTaskToUser(
        AppDbContext dbContext,
        string taskId,
        string userId)
    {
        var task = await dbContext.Tasks.FindAsync(taskId);
        if (task == null) throw new GraphQLException("Task not found.");
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.IdentityId == userId);
        if (user == null) throw new GraphQLException("User not found.");

        task.AssignedToId = user.Id;
        task.AssignedTo = user;
        await dbContext.SaveChangesAsync();
        return task;
    }
    
    [Authorize]
    public async Task<string> GetAdminRights(
        AppDbContext dbContext,
        ClaimsPrincipal claimsPrincipal)
    {
        var userId = claimsPrincipal.FindFirstValue(FirebaseUserClaimType.ID);
        
        try
        {
            var claims = new Dictionary<string, object>
            {
                { "role", "Admin" }
            };
            await FirebaseAuth.DefaultInstance.SetCustomUserClaimsAsync(userId, claims);
        }
        catch (Exception)
        {
            return "Could not set user rights";
        }
        
        return "You are an admin";
    }
}