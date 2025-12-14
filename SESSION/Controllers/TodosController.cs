using Microsoft.AspNetCore.Mvc;
using SESSION.Services;
using SESSION.ViewModels;
using System.Collections.Generic;
using System.Text.Json;

namespace SESSION.Controllers
{
    public class TodosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(TodoAddVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();

            }
            string s = HttpContext.Session.GetString("list");
            if (s == null)
            {
            List<TodoAddVM> list = new List<TodoAddVM>();
            list.Add(vm);
            string listchaine = JsonSerializer.Serialize(list);
               HttpContext.Session.SetString("list", listchaine);
            }
            else
            {
                List<TodoAddVM> liste = JsonSerializer.Deserialize<List<TodoAddVM>>(s);
                liste.Add(vm);
                string listchaine = JsonSerializer.Serialize(liste);
                HttpContext.Session.SetString("list", listchaine);

            }

            //
            return RedirectToAction(nameof(Index));

        }


        [HttpPost]
        public IActionResult Delete(string libelle)
        {
            var todos = SessionManagerService
                .getFromSession<List<TodoAddVM>>("list", HttpContext.Session)
                ?? new List<TodoAddVM>();

            var todoToDelete = todos
                .FirstOrDefault(t => t.Libelle == libelle);

            if (todoToDelete != null)
            {
                todos.Remove(todoToDelete);
            }

            HttpContext.Session.SetString(
                "list",
                JsonSerializer.Serialize(todos)
            );

            return RedirectToAction("Index");
        }
    }
}
    
