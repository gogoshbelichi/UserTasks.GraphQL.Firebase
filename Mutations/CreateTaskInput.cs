namespace UserTasks.GraphQL.Mutations;

public record CreateTaskInput(string Title, string? Description, string? Status);