using DataAccessLayer.Repositories;
using EntitiesLayer;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer
{
    public class TodoService //Marina Jendrašić
    {
        public List<TODO_lista> GetTodosByDogadaj(int dogadajId)
        {
            using (var repo = new TodoRepository())
            {
                return repo.GetTodosByDogadaj(dogadajId).ToList();
            }
        }

        public bool AddTodo(TODO_lista todo)
        {
            using (var repo = new TodoRepository())
            {
                return repo.Add(todo) > 0;
            }
        }

        public bool UpdateTodo(TODO_lista todo)
        {
            using (var repo = new TodoRepository())
            {
                return repo.Update(todo) > 0;
            }
        }

        public bool RemoveTodo(TODO_lista todo)
        {
            using (var repo = new TodoRepository())
            {
                return repo.Remove(todo) > 0;
            }
        }
    }
}