using Microsoft.AspNetCore.Mvc;
using UTS_PRG4_20231_003.Models;

namespace UTS_PRG4_20231_003.Controllers
{
    public class MobilController : Controller
    {
        private readonly Mobil _mobilRepository;
        public MobilController(IConfiguration configuration)
        {
            _mobilRepository = new Mobil(configuration);
        }
        public IActionResult Index()
        {
            return View(_mobilRepository.getAllData());
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(MobilModel mobilModel)
        {
            if (ModelState.IsValid)
            {
                _mobilRepository.insertData(mobilModel);
                TempData["SuccessMessage"] = "Data berhasil ditambahkan";
                return RedirectToAction("Index");
            }
            return View(mobilModel);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            MobilModel mobilModel = _mobilRepository.getData(id);
            if (mobilModel == null)
            {
                return NotFound();
            }
            return View(mobilModel);
        }

        [HttpPost]
        public IActionResult Edit(MobilModel mobilModel)
        {
            if (ModelState.IsValid)
            {
                MobilModel newmobilmodel = _mobilRepository.getData(mobilModel.Id);

                if (newmobilmodel == null)
                {
                    return NotFound();
                }

                newmobilmodel.NamaMobil = mobilModel.NamaMobil;
                newmobilmodel.StokMobil = mobilModel.StokMobil;

                _mobilRepository.updatetData(newmobilmodel);
                TempData["SuccessMessage"] = "MobilModel Berhasil diUpdate";
                return RedirectToAction("Index");
            }
            return View(mobilModel);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var response = new { success = false, message = "Gagal menghapus Mobil." };
            try
            {
                if (id != 0)
                {
                    _mobilRepository.deleteData(id);
                    response = new { success = true, message = "Mobil berhasil dihapus." };
                }
                else
                {
                    response = new { success = false, message = "Mobil tidak ditemukan." };
                }
            }
            catch (Exception ex)
            {
                response = new { success = false, message = ex.Message };
            }
            return Json(response);
        }
    }
}
