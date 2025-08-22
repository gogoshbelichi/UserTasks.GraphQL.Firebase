namespace UserTasks.GraphQL.Entities;

public class UserEntity
{
    public Guid Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Role { get; private set; } = string.Empty;
    public string IdentityId { get; private set; } = string.Empty;
    
    public ICollection<TaskEntity> CreatedTasks { get; set; } = [];
    public ICollection<TaskEntity> AssignedTasks { get; set; } = [];

    public UserEntity(string email, string username, string role, string identityId)
    {
        Email = email;
        Username = username;
        Role = role;
        IdentityId = identityId;
        CreatedTasks = [];
        AssignedTasks = [];
    }

    private UserEntity(){}
}