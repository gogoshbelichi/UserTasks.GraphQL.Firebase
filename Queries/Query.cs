using System.Security.Claims;
using FirebaseAdminAuthentication.DependencyInjection.Models;
using HotChocolate.Authorization;
using UserTasks.GraphQL.Entities;
using UserTasks.GraphQL.Persistence;

namespace UserTasks.GraphQL.Queries
{
    [QueryType]
    public class Query
    {
        [Authorize]
        public IQueryable<TaskEntity> GetTasks(
            AppDbContext dbContext,
            [Service] IHttpContextAccessor httpContextAccessor)
        {
            var user = httpContextAccessor.HttpContext!.User;
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = user.FindFirst(ClaimTypes.Role)?.Value;

            var userEntity = dbContext.Users.FirstOrDefault(u => u.IdentityId == userId);
            
            var query = dbContext.Tasks.AsQueryable();
            if (role == "User")
            {
                query = query.Where(t => t.CreatedById == userEntity.Id || t.AssignedToId == userEntity.Id);
            }
            return query;
        }
        
        [Authorize]
        public async Task<TaskEntity?> GetTask(
            AppDbContext dbContext,
            [Service] IHttpContextAccessor httpContextAccessor,
            Guid id)
        {
            var user = httpContextAccessor.HttpContext!.User;
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = user.FindFirst(ClaimTypes.Role)?.Value;

            var userEntity = dbContext.Users.FirstOrDefault(u => u.IdentityId == userId);

            var task = await dbContext.Tasks.FindAsync(id);
            if (task == null) throw new GraphQLException("Task not found.");
            if (role == "User" && task.CreatedById != userEntity.Id && task.AssignedToId != userEntity.Id)
                throw new GraphQLException("You do not have permission to view this task.");
            return task;
        }
        
        [Authorize(Roles = ["Administrator"])]
        public IQueryable<UserEntity> GetUsers(AppDbContext dbContext)
        {
            return dbContext.Users;
        }
        
        [Authorize]
        public string? GetMe(ClaimsPrincipal? user, [Service] ILogger<Query> logger, ClaimsPrincipal claimsPrincipal)
        {
            var userId = claimsPrincipal.FindFirstValue(FirebaseUserClaimType.ID) ?? "Unknown user";
            var role = claimsPrincipal.FindFirstValue("role") ?? "User";
            logger.LogInformation("User: {user}", userId);
            return $"{userId} {role}";
        }
        
        public string? GetHello() => "Hello";
    }
}
