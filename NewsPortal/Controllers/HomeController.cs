using System.Diagnostics;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsPortal.Data;
using NewsPortal.Models;

namespace NewsPortal.Controllers
{
    public class HomeController : Controller
    {
        private readonly BlobContainerClient? _blobContainerClient;
        private readonly ApplicationDbContext _db;

        public HomeController(BlobContainerClient blobContainerClient, ApplicationDbContext db)
        {
            _blobContainerClient = blobContainerClient;
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var newsList = await _db.News.ToListAsync();

            return View(newsList);
        }


        // GET
        [HttpGet]
        [Authorize]
        public IActionResult Upload()
        {
            return View();
        }

        // POST
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Upload(IFormFile imageFile, string name, string description)
        {
            if (imageFile == null || imageFile.Length == 0)
                return BadRequest("Файл не знайдено");

            // Завантажуємо зображення в Blob Storage
            var blobClient = _blobContainerClient?.GetBlobClient(imageFile.FileName);
            await blobClient!.UploadAsync(imageFile.OpenReadStream(), overwrite: true);

            // Створюємо об'єкт News і зберігаємо в БД
            var newsItem = new News
            {
                Name = name,
                Description = description,
                Image = blobClient.Uri.AbsoluteUri
            };

            _db.News.Add(newsItem);
            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // Перегляд однієї новини (зображення)
        public IActionResult ViewNews(string url)
        {
            var news = new News() { Image = url };
            return View(news);
        }
    }
}
