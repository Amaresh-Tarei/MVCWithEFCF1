using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Data.Entity;
using MVCWithEFCF1.Models;

namespace MVCWithEFCF1.Controllers
{
    public class ProductController : Controller
    {
        StoreDbContext dc = new StoreDbContext();
        public ViewResult DisplayProducts()
        {
            var products = dc.Products.Include(p => p.Category).Where(p => p.Discontinued == false);
            return View(products);
        }
        public ViewResult DisplayProduct(int Id)
        {
            var product = dc.Products.Include(P => P.Category).Where(
      P => P.Id == Id && P.Discontinued == false).Single();
            return View(product);
        }
 
        public ViewResult AddProduct()
        {
            ViewBag.CategoryId = new SelectList(dc.Categories, "CategoryId", "CategoryName");
            return View();
        }
        [HttpPost]
        public ActionResult AddProduct(Product product, HttpPostedFileBase selectedFile)
        {
            if (selectedFile != null)
            {
                string folderPath = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fileExtension = Path.GetExtension(selectedFile.FileName);
                string newFileName = Guid.NewGuid() + fileExtension;
                selectedFile.SaveAs(folderPath + newFileName);

                BinaryReader br = new BinaryReader(selectedFile.InputStream);
                product.ProductImage = br.ReadBytes(selectedFile.ContentLength);
                product.ProductImageName = newFileName;
            }

            if (ModelState.IsValid)
            {
                dc.Products.Add(product);
                dc.SaveChanges();
                return RedirectToAction("DisplayProducts");
            }

            // 🔴 reload dropdown (VERY IMPORTANT)
            ViewBag.CategoryId = new SelectList(dc.Categories, "CategoryId", "CategoryName");

            return View(product);
        }

        public ViewResult EditProduct(int Id)
        {
            var product = dc.Products.Find(Id);
            TempData["ProductId"] = product.ProductImage;
            TempData["ProductImageName"] = product.ProductImageName;
            ViewBag.CategoryId = new SelectList(dc.Categories, "CategoryId", "CategoryName");
            return View(product);
        }
        public RedirectToRouteResult UpdateProduct(Product product, HttpPostedFileBase selectedFile)
        {
            if (selectedFile != null)
            {
                string folderPath = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                string fileExtension = Path.GetExtension(selectedFile.FileName);
                string newFileName = Guid.NewGuid() + fileExtension;
                selectedFile.SaveAs(folderPath + newFileName);
                BinaryReader br = new BinaryReader(selectedFile.InputStream);
                product.ProductImage = br.ReadBytes(selectedFile.ContentLength);
                product.ProductImageName = newFileName;
            }
            else
            {
                product.ProductImage = (byte[])TempData["ProductImage"];
                product.ProductImageName = (string)TempData["ProductImageName"];
            }
            dc.Entry(product).State = EntityState.Modified;
            dc.SaveChanges();
            return RedirectToAction("DisplayProducts");
        }
        public RedirectToRouteResult DeleteProduct(int Id)
        {
            Product product = dc.Products.Find(Id);
            product.Discontinued = true;
            dc.Entry(product).State = EntityState.Modified;
            dc.SaveChanges();
            return RedirectToAction("DisplayProducts");
        }
    }
}