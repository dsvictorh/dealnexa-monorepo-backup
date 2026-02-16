using DataLayer.Database.Entities;

namespace DataLayer.Constants
{
    public class EntityValues
    {
        public static readonly Dictionary<int, OrganizationRole> OrganizationRoles = new()
        { 
            [1] = new OrganizationRole { Id = 1, Name = "Admin" },
            [2] = new OrganizationRole { Id = 2, Name = "Member" }
        };
    }
}
