using WebGoatCore.Models;
using WebGoatCore.Data;
using Microsoft.AspNetCore.Mvc;
using System;

namespace WebGoatCore.Controllers
{
    [Route("[controller]/[action]")]
    public class CartController : Controller
    {
        private readonly IProductRepository _productRepository;

        public CartController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        private Cart GetCart()
        {
            HttpContext.Session.TryGet<Cart>("Cart", out var cart);
            if(cart == null)
            {
                cart = new Cart();
            }
            return cart;
        }

        public IActionResult Index()
        {
            return View(GetCart());
        }

        [HttpPost("{productId}")]
        // Could use a ushort quantity to prevent negative values
        public IActionResult AddOrder(int productId, short quantity)
        {
            // Added a const to define the maximum quantity allowed per product line.
            const int maksAntalPrVarelinje = 1000;

            // Validate that the quantity is greater than zero.
            if(quantity <= 0)
            {
                return RedirectToAction("Details", "Product", new { productId = productId, quantity = quantity });
            }
            
            // Validate that the quantity does not exceed the maximum allowed per product line.
            if (quantity > maksAntalPrVarelinje)
            {
            return BadRequest("Vareantallet må ikke overstige 1000.");
            }

            var product = _productRepository.GetProductById(productId);

            var cart = GetCart();
            if(!cart.OrderDetails.ContainsKey(productId))
            {
                var orderDetail = new OrderDetail()
                {
                    Discount = 0.0F,
                    ProductId = productId,
                    Quantity = quantity,
                    Product = product,
                    UnitPrice = product.UnitPrice
                };
                cart.OrderDetails.Add(orderDetail.ProductId, orderDetail);
            }
            else
            {
                // If the product is already in the cart, update the quantity
                var originalOrder = cart.OrderDetails[productId];
                // Calculate the new total quantity
                int samletAntal = originalOrder.Quantity + quantity;
                // Validate that the new total quantity does not exceed the maximum allowed per product line
                if (samletAntal > maksAntalPrVarelinje)
                {
                    return BadRequest("Det samlede vareantal må ikke overstige 1000.");
                }
                // Update the quantity of the existing order detail
                originalOrder.Quantity = (short)samletAntal;
            }

            HttpContext.Session.Set("Cart", cart);

            return RedirectToAction("Index");
        }

        [HttpGet("{productId}")]
        public IActionResult RemoveOrder(int productId)
        {
            try
            {
                var cart = GetCart();
                if (!cart.OrderDetails.ContainsKey(productId))
                {
                    return View("RemoveOrderError", string.Format("Product {0} was not found in your cart.", productId));
                }

                cart.OrderDetails.Remove(productId);
                HttpContext.Session.Set("Cart", cart);

                Response.Redirect("~/ViewCart.aspx");
            }
            catch (Exception ex)
            {
                return View("RemoveOrderError", string.Format("An error has occurred: {0}", ex.Message));
            }

            return RedirectToAction("Index");
        }
    }
}