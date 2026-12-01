using WebGoatCore.Models;
using WebGoatCore.Data;
using Microsoft.AspNetCore.Mvc;
using System;
using Microsoft.AspNetCore.Http;

namespace WebGoatCore.Controllers
{
    [Route("[controller]/[action]")]
    public class CartController : Controller
    {
        private readonly ProductRepository _productRepository;

        public CartController(ProductRepository productRepository)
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
        
        // Returns an error result if the quantity is invalid, otherwise null.
        // Extracted the validation from AddOrder method to allow for easier testing.
        // This allows us to use only ValidateQuantity, witout mocking the whole context for AddOrder.
        private const int minQuantity = 1;
        private const int maxQuantity = 1000;
        private IActionResult? ValidateQuantity(short quantity)
        {   
            // If the quantity is less than or equal to zero, return a bad request.
            if(quantity < minQuantity)
            {   
                return BadRequest("Vareantallet skal være større end 0.");
            }

            // If the quantity exceeds the maximum allowed per product line, return a bad request.
            if (quantity > maxQuantity)
            {
                return BadRequest("Vareantallet må ikke overstige 1000.");
            }

            return null;
        }

        [HttpPost("{productId}")]
        // Could use a ushort quantity to prevent negative values
        public IActionResult AddOrder(int productId, short quantity)
        {
            var quantityError = ValidateQuantity(quantity);
            if (quantityError != null)
            {
                return quantityError;
            }

            var product = _productRepository.GetProductById(productId);
            var cart = GetCart();
            
            // If the product is not already in the cart, add it as a new order detail.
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
                int samletAntal = originalOrder.Quantity + quantity;
                
                // Validate that the new total quantity does not exceed the maximum allowed per product line
                var validatedQuantity = ValidateQuantity((short)samletAntal);
                if (validatedQuantity != null)
                {
                    return validatedQuantity;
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