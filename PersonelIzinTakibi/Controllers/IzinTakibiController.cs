using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using PersonelIzinTakibi.Data;
using PersonelIzinTakibi.Models;

namespace PersonelIzinTakibi.Controllers
{
    public class IzinTakibiController : Controller
    {

        private readonly ILogger<IzinTakibiController> _logger;
        private readonly AppDbContext _appDbContext;
        public IzinTakibiController(ILogger<IzinTakibiController> logger, AppDbContext appDbContext)
        {
            _logger = logger;
            _appDbContext = appDbContext;
        }

        public IActionResult Index()
        {
            var personeller = _appDbContext.IzinTakibiler.ToList();
            return View(personeller);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(IzinTakibi izinTakibi, IFormFile Foto)
        {
           if (ModelState.IsValid)
            {
                if(Foto != null)
                {
                    var uzanti=Path.GetExtension(Foto.FileName);
                    var yeniAd=Guid.NewGuid().ToString()+uzanti;
                    var yol=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\images",yeniAd);
                    if (Foto.ContentType == "image/png" || Foto.ContentType == "image/jpg" || Foto.ContentType == "image/jpeg")
                    {
                        using(var stream=new FileStream(yol, FileMode.Create))
                        {
                            try
                            {
                                Foto.CopyTo(stream);
                                izinTakibi.Foto=yeniAd;
                                _appDbContext.IzinTakibiler.Add(izinTakibi);
                                _appDbContext.SaveChanges();
                                return RedirectToAction("Index","IzinTakibi");
                            }
                            catch(System.Exception)
                            {
                                throw;
                            }
                        }
                    }else ViewBag.Error="Hatalı Dosya Formatı";
                }else ViewBag.Error="Önce Foto Yükle";
            }
            return View(izinTakibi);


        }


        public IActionResult Delete(int id)
        {
            var tarif = _appDbContext.IzinTakibiler.FirstOrDefault(x=>x.id==id);
            if (tarif != null)
            {
                _appDbContext.IzinTakibiler.Remove(tarif);
                _appDbContext.SaveChanges();
                TempData["mesaj"]="Personel Silindi";
            }
            else
            {
                TempData["mesaj"]="Personel Silinemedi";
            }

            return RedirectToAction("Index","IzinTakibi");
        }










        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}
