using APIGateway.Enums;

namespace APIGateway.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthorizeAttribute : Attribute
    {
        public string? Permission { get; }
        public AuthorizationEntity Entity { get; }

        public AuthorizeAttribute(
            string? permission = null,
            AuthorizationEntity entity = AuthorizationEntity.Organization
        )
        {
            this.Permission = permission;;
            this.Entity = entity;
        }
    }
}
