using Microsoft.AspNetCore.Mvc;
using UTS_PRG4_20231_003.Models;

namespace UTS_PRG4_20231_003.Controllers
{
    public class PembelianController : Controller
    {
        private readonly Pembelian _beliRepost;

        public PembelianController(IConfiguration configuration)
        {
            _beliRepost = new Pembelian(configuration);
        }

        public IActionResult Index()
        {
            var mobilList = _beliRepost.GetAllMobil();
            ViewBag.MobilList = mobilList;
            return View(_beliRepost.GetAllData());
        }

        [HttpGet]
        public IActionResult Create()
        {
            var mobilList = _beliRepost.GetAllMobil();
            ViewBag.MobilList = mobilList;
            return View();
        }

        [HttpPost]
        public IActionResult Create(PembelianModel pembelianModel)
        {
            if (ModelState.IsValid)
            {
                _beliRepost.insertData(pembelianModel);
                TempData["SuccessMessage"] = "Data berhasil ditambahkan";
                return RedirectToAction("Index");
            }

            var mobilList = _beliRepost.GetAllMobil();
            ViewBag.MobilList = mobilList;

            return View(pembelianModel);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            PembelianModel pembelianModel = _beliRepost.getData(id);
            if (pembelianModel == null)
            {
                return NotFound();
            }
            var mobilList = _beliRepost.GetAllMobil();
            ViewBag.MobilList = mobilList;

            return View(pembelianModel);
        }

        [HttpPost]
        public IActionResult Edit(PembelianModel pembelianModel)
        {
            if (ModelState.IsValid)
            {
                PembelianModel newpembelianModel = _beliRepost.getData(pembelianModel.id);

                if (newpembelianModel == null)
                {
                    return NotFound();
                }

                newpembelianModel.id_mobil = pembelianModel.id_mobil;
                newpembelianModel.jumlah = pembelianModel.jumlah;

                _beliRepost.updateData(newpembelianModel);
                TempData["SuccessMessage"] = "MobilModel Berhasil diUpdate";
                return RedirectToAction("Index");
            }
            return View(pembelianModel);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var response = new { success = false, message = "Gagal menghapus Mobil." };
            try
            {
                if (id != 0)
                {
                    _beliRepost.deleteData(id);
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
