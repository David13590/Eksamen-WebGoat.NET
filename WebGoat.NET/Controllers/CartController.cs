using WebGoatCore.Models;
using WebGoatCore.Data;
using Microsoft.AspNetCore.Mvc;
using System;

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

            if (cart == null)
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
        public IActionResult AddOrder(int productId, short quantity)
        {
            // Validerer model binding.
            if (!ModelState.IsValid)
            {
                return BadRequest("Invalid input.");
            }

            try
            {
                // Validate the user input with the Quantity domain primitive based on the validation rules.
                var validatedQuantity = new Quantity(quantity);

                var product = _productRepository.GetProductById(productId);

                // Kontrollerer, at produktet eksisterer.
                if (product == null)
                {
                    return NotFound("Product not found.");
                }

                var cart = GetCart();

                // If the product is not in the cart, add it.
                if (!cart.OrderDetails.ContainsKey(productId))
                {
                    var orderDetail = new OrderDetail()
                    {
                        Discount = 0.0F,
                        ProductId = productId,
                        Quantity = validatedQuantity,
                        Product = product,
                        UnitPrice = product.UnitPrice
                    };

                    cart.OrderDetails.Add(
                        orderDetail.ProductId,
                        orderDetail
                    );
                }
                // Else update the quantity of the existing product in the cart.
                else
                {
                    var originalOrder = cart.OrderDetails[productId];

                    // Bevarer objektinvarianten ved ændring af antal.
                    originalOrder.Quantity =
                        originalOrder.Quantity.Add(validatedQuantity);
                }

                HttpContext.Session.Set("Cart", cart);

                return RedirectToAction("Index");
            }
            catch (ArgumentOutOfRangeException)
            {
                // Kontrolleret fejlhåndtering ved ugyldigt antal.
                return BadRequest("Quantity must be between 1 and 1000.");
            }
        }

        [HttpGet("{productId}")]
        public IActionResult RemoveOrder(int productId)
        {
            try
            {
                var cart = GetCart();

                if (!cart.OrderDetails.ContainsKey(productId))
                {
                    return View("RemoveOrderError",
                        string.Format("Product {0} was not found in your cart.", productId));
                }

                cart.OrderDetails.Remove(productId);
                HttpContext.Session.Set("Cart", cart);

                Response.Redirect("~/ViewCart.aspx");
            }
            catch (Exception ex)
            {
                return View("RemoveOrderError",
                    string.Format("An error has occurred: {0}", ex.Message));
            }

            return RedirectToAction("Index");
        }
    }
}