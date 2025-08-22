using UserTasks.GraphQL.Entities;

namespace UserTasks.GraphQL.Types;

public class UserType : ObjectType<UserEntity>
{
    protected override void Configure(IObjectTypeDescriptor<UserEntity> descriptor)
    {
        descriptor.Field(u => u.Id).Type<IdType>();
        descriptor.Field(u => u.Username).Type<NonNullType<StringType>>();
        descriptor.Field(u => u.Email).Type<NonNullType<StringType>>();
        descriptor.Field(u => u.Role).Type<NonNullType<StringType>>();
    }
}