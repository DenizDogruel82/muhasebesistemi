using Microsoft.AspNetCore.Mvc;
using muhasebesistemi.Models;

namespace muhasebesistemi.Controllers
{
    public class PersonelController : Controller
    {
        private readonly Appdbcontext _context;

        public PersonelController(Appdbcontext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var personels = _context.Personels.ToList();
            return View(personels);
        }
        [HttpPost]
        public IActionResult CreatePersonel(Personel p)
        {
            _context.Personels.Add(p);
            _context.SaveChanges();
            return RedirectToAction("Index");

        }
        [HttpGet]
        public IActionResult CreatePersonel()
        {
            return View();


        }
        [HttpPost]
        public IActionResult UpdatePersonel(Personel p)
        {
            _context.Personels.Update(p);
            _context.SaveChanges();
            return RedirectToAction("Index");

        }
        [HttpGet]
        public IActionResult UpdatePersonel(int? id)

        {

            var personel=_context.Personels.Find(id);


            return View(personel);


        }
        public IActionResult DeletePersonel(int? id)
        {
            var personel = _context.Personels.Find(id);
            if (personel != null)
            {
                _context.Personels.Remove(personel);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

    }
}
