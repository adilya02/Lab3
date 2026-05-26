using Lab3_SafiullinaAI_BPI2302.Models;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Serialization;

namespace Lab3_SafiullinaAI_BPI2302.Controllers
{
    public class VegetablesController : Controller
    {
        private List<Vegetable> GetAllVegetables()
        {
            return new List<Vegetable>
            {
                new Vegetable { Id = 1, Name = "Картофель" },
                new Vegetable { Id = 2, Name = "Морковь" },
                new Vegetable { Id = 3, Name = "Лук" },
                new Vegetable { Id = 4, Name = "Капуста" },
                new Vegetable { Id = 5, Name = "Свекла" },
                new Vegetable { Id = 6, Name = "Помидор" },
                new Vegetable { Id = 7, Name = "Огурец" },
                new Vegetable { Id = 8, Name = "Перец" },
                new Vegetable { Id = 9, Name = "Редис" },
                new Vegetable { Id = 10, Name = "Баклажан" },
                new Vegetable { Id = 11, Name = "Тыква" },
                new Vegetable { Id = 12, Name = "Кабачок" },
                new Vegetable { Id = 13, Name = "Чеснок" },
                new Vegetable { Id = 14, Name = "Укроп" },
                new Vegetable { Id = 15, Name = "Петрушка" }
            };
        }
        public ActionResult FirstViewMethod()
        {
            
            return View(GetAllVegetables());
        }
        public IActionResult SecondViewModel()
        {
            var sorted = GetAllVegetables().OrderBy(v => v.Name).ToList();
            return View(sorted);
        }

        // Метод 3: группировка по первой букве (задание)
        public IActionResult ThirdViewMethod()
        {
            var grouped = GetAllVegetables()
                .GroupBy(v => v.Name[0].ToString())
                .OrderBy(g => g.Key);
            return View(grouped);
        }
    }
}
   