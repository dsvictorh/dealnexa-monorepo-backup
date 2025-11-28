
using Microsoft.EntityFrameworkCore.ChangeTracking;
using DataLayer.Entity;
using DataLayer.Entity.Models;

namespace DataLayer.Repositories
{
   internal class UserRepository : IRepository<User>
   {
      private readonly DealNexaDB _database;

      public UserRepository(DealNexaDB database)
      {
         this._database = database;
      }

      public IQueryable<User> Query
      {
         get { 
            return this._database.User;
         }
      }

      public EntityEntry<User> Delete(User entity)
      {
         return this._database.User.Remove(entity);
      }

      public EntityEntry<User> Insert(User entity)
      {
         return this._database.User.Add(entity);
      }

      public EntityEntry<User> Update(User entity)
      {
         return this._database.Set<User>().Update(entity);
      }
   }
}
