namespace UserTasks.GraphQL.Mutations;

public record UpdateTaskInput(string? Title, string? Description, string? Status);