using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccessLayer.Repositories
{
    public class TodoRepository : Repository<TODO_lista> //Marina Jendrašić
    {
        public TodoRepository() : base(new PlanitModel()) { }

        public override int Update(TODO_lista entity, bool saveChanges = true)
        {
            var todo = Entities.Find(entity.todo_ID);
            if (todo != null)
            {
                todo.Naziv = entity.Naziv;
                todo.Rok = entity.Rok;
                todo.Status = entity.Status;
                todo.Dogadaj_id = entity.Dogadaj_id;

                if (saveChanges) return SaveChanges();
            }
            return 0;
        }

        public IQueryable<TODO_lista> GetTodosByDogadaj(int dogadajId)
        {
            var query = from t in Entities
                        where t.Dogadaj_id == dogadajId
                        select t;
            return query;
        }
    }
}