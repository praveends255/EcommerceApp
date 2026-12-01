using Microsoft.AspNetCore.Mvc;
using EcommerceApp.Models;
using EcommerceApp.Data;
using EcommerceApp.Models.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using EcommerceApp.Models.Users;


namespace EcommerceApp.Controllers
{
    [Authorize(Roles = "admin,seller")]
    [AutoValidateAntiforgeryToken]
    public class ProductController : Controller
    {
        private readonly IWebHostEnvironment _environment;
        private readonly AppDbContext _context;

        private readonly UserManager<ApplicationUser> _userManager;

        public ProductController(AppDbContext context, IWebHostEnvironment environment, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _environment = environment;
            _userManager = userManager;
        }
        public IActionResult Index(string? search, string? sortOrder, string? category, int pageNumber = 1, int pageSize = 3)
        {
            if(pageSize < 3 || pageSize > 3)
            {
                pageSize = 3;
            }

            IQueryable<Product> products = _context.Products;

            if(User.IsInRole("seller"))
            {
                var userId = _userManager.GetUserId(User);
                products = products.Where(p => p.SellerId == userId);
            }

            if(!string.IsNullOrWhiteSpace(search))
            {
                products = products.Where(p => p.ProductName.Contains(search.ToLower()) || p.Category.Contains(search.ToLower()));
            }
            if(sortOrder == "price_asc")
            {
                products = products.OrderBy(p => p.Price);
            }
            else if(sortOrder == "price_desc")
            {
                products = products.OrderByDescending(p => p.Price);
            }
            else if(sortOrder == "name_asc")
            {
                products = products.OrderBy(p => p.ProductName);
            }
            else if(sortOrder == "name_desc")
            {
                products = products.OrderByDescending(p => p.ProductName);
            }

            if(!string.IsNullOrWhiteSpace(category))
            {
                products = products.Where(p => p.Category == category);
            }

            int totalProducts = products.Count();
            int totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
            if(pageNumber < 1)
            {
                pageNumber = 1;
            }
            else if(pageNumber > totalPages && totalPages > 0)
            {
                pageNumber = totalPages;
            }
            int skip = (pageNumber - 1) * pageSize;
            var result = products.Skip(skip).Take(pageSize).ToList();

            ProductListViewModel model = new ProductListViewModel();

            model.Products = result;
            model.PageNumber = pageNumber;
            model.PageSize = pageSize;
            model.TotalPages = totalPages;
            model.TotalProducts = totalProducts;

            return View(model);
        }

        public IActionResult Create()
        {
            return View(new ProductFormViewModel());
        }

        [HttpPost]
        public IActionResult Create(ProductFormViewModel model)
        {   
            if(model.ImageFile == null)
            {
                ModelState.AddModelError(nameof(model.ImageFile), "Please select an image");
            }


            if (ModelState.IsValid)
            {
                // Getting the uploaded image file after validation.

                var imageFile = model.ImageFile!;

                // Creating unique file name of image.
                var newFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);

                // Creating physical file path to save image.
                var uploadFolder = Path.Combine(_environment.WebRootPath, "images/products");

                Directory.CreateDirectory(uploadFolder);
                var ImageFilePath = Path.Combine(uploadFolder, newFileName);

                // Getting UserID

                var userId = _userManager.GetUserId(User);

                

                Product obj = new Product();
                obj.ProductName = model.ProductName;
                obj.Price = model.Price;
                obj.Description = model.Description;
                obj.Category = model.Category;
                obj.ImagePath = "/images/products/" + newFileName;
                obj.CreatedAt = DateTime.Now;
                obj.SellerId = userId!;

                //Saving image at created file path.
                using (var stream = System.IO.File.Create(ImageFilePath))
                {
                    imageFile.CopyTo(stream);
                }

                _context.Products.Add(obj);
                _context.SaveChanges();


                return RedirectToAction("Index");
            }
            else
            {
                return View(model);
            }
        }

        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }

            if(User.IsInRole("seller") && product.SellerId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            ProductFormViewModel model = new ProductFormViewModel();
            model.ProductId = product.ProductId;
            model.ProductName = product.ProductName;
            model.Price = product.Price;
            model.Description = product.Description;
            model.Category = product.Category;
            model.ExistingImagePath = product.ImagePath;

            
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(ProductFormViewModel model)
        {
            var product = _context.Products.Find(model.ProductId);

            if(product == null)
            {
                return NotFound();
            }

            if(User.IsInRole("seller") && product.SellerId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            string? oldImageFullPath = null;

            if (ModelState.IsValid)
            {
                product.ProductName = model.ProductName;
                product.Price = model.Price;
                product.Category = model.Category;
                product.Description = model.Description;

                if(model.ImageFile != null)
                {
                    oldImageFullPath = Path.Combine(_environment.WebRootPath, product.ImagePath.TrimStart('/'));
                    var newFileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ImageFile.FileName);
                    var uploadFolder = Path.Combine(_environment.WebRootPath, "images/products");

                    Directory.CreateDirectory(uploadFolder);
                    var imageFileName = Path.Combine(uploadFolder, newFileName);


                    using (var stream = System.IO.File.Create(imageFileName))
                    {
                        model.ImageFile.CopyTo(stream);
                    }

                    product.ImagePath = "/images/products/" + newFileName;

                }

                _context.SaveChanges();

                if (oldImageFullPath != null && System.IO.File.Exists(oldImageFullPath))
                {
                    System.IO.File.Delete(oldImageFullPath);
                }

                return RedirectToAction("Index");

            }

            return View(model);

        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);

            if(product == null)
            {
                return NotFound();
            }

            if(User.IsInRole("seller") && product.SellerId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            return View(product);
        }


        [HttpPost]
        public IActionResult DeleteConfirmed(int ProductId)
        {
            var product = _context.Products.Find(ProductId);

            

            if (product == null)
            {
                return NotFound();
            }

            if(User.IsInRole("seller") && product.SellerId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            var physicalPath = Path.Combine(_environment.WebRootPath, product.ImagePath.TrimStart('/'));

            _context.Products.Remove(product);

            _context.SaveChanges();

            if (System.IO.File.Exists(physicalPath))
            {
                System.IO.File.Delete(physicalPath);
            }

            return RedirectToAction("Index");


        }
    }
}
