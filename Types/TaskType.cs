using UserTasks.GraphQL.Entities;

namespace UserTasks.GraphQL.GraphQL.Types;

public class TaskType : ObjectType<TaskEntity>
{
    protected override void Configure(IObjectTypeDescriptor<TaskEntity> descriptor)
    {
        descriptor.Field(t => t.Id).Type<IdType>();
        descriptor.Field(t => t.Title).Type<NonNullType<StringType>>();
        descriptor.Field(t => t.Description).Type<StringType>();
        descriptor.Field(t => t.Status).Type<NonNullType<StringType>>();
        descriptor.Field(t => t.CreatedById).Type<NonNullType<StringType>>();
        descriptor.Field(t => t.AssignedToId).Type<NonNullType<StringType>>();
        descriptor.Field(t => t.AssignedTo).Type<ObjectType<UserEntity>>();
    }
}