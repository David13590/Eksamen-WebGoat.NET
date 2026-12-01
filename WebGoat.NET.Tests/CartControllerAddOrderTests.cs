using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebGoatCore;
using WebGoatCore.Controllers;
using WebGoatCore.Data;
using WebGoatCore.Models;
using Xunit;

namespace WebGoat.NET.Tests
{
    public class CartControllerAddOrderTests
    {
        private class FakeProductRepository : IProductRepository
        {
            public Product GetProductById(int productId) =>
                new Product { ProductId = productId, ProductName = "Test", UnitPrice = 10 };
        }

        private class FakeSession : ISession
        {
            private readonly Dictionary<string, byte[]> _store = new();
            public bool IsAvailable => true;
            public string Id => "test";
            public IEnumerable<string> Keys => _store.Keys;
            public void Clear() => _store.Clear();
            public System.Threading.Tasks.Task CommitAsync(System.Threading.CancellationToken ct = default) =>
                System.Threading.Tasks.Task.CompletedTask;
            public System.Threading.Tasks.Task LoadAsync(System.Threading.CancellationToken ct = default) =>
                System.Threading.Tasks.Task.CompletedTask;
            public void Remove(string key) => _store.Remove(key);
            public void Set(string key, byte[] value) => _store[key] = value;
            public bool TryGetValue(string key, out byte[] value) => _store.TryGetValue(key, out value!);
        }

        private static (CartController controller, FakeSession session) Create()
        {
            var session = new FakeSession();
            var context = new DefaultHttpContext { Session = session };
            var controller = new CartController(new FakeProductRepository())
            {
                ControllerContext = new ControllerContext { HttpContext = context }
            };
            return (controller, session);
        }

        private static Cart GetCart(FakeSession session)
        {
            Assert.True(session.TryGet<Cart>("Cart", out var cart));
            return cart!;
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void AddOrder_QuantityBelowMin_RedirectsToProductDetails(short quantity)
        {
            var (controller, session) = Create();

            var result = controller.AddOrder(1, quantity);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Details", redirect.ActionName);
            Assert.Equal("Product", redirect.ControllerName);
            Assert.False(session.TryGet<Cart>("Cart", out _));
        }

        [Theory]
        [InlineData(1)]
        [InlineData(1000)]
        public void AddOrder_QuantityAtBoundary_AddsToCart(short quantity)
        {
            var (controller, session) = Create();

            var result = controller.AddOrder(1, quantity);

            Assert.Equal("Index", Assert.IsType<RedirectToActionResult>(result).ActionName);
            Assert.Equal(quantity, GetCart(session).OrderDetails[1].Quantity);
        }

        [Fact]
        public void AddOrder_QuantityAboveMax_ReturnsBadRequest()
        {
            var (controller, session) = Create();

            var result = controller.AddOrder(1, 1001);

            Assert.IsType<BadRequestObjectResult>(result);
            Assert.False(session.TryGet<Cart>("Cart", out _));
        }

        [Fact]
        public void AddOrder_ExistingLineWithinMax_SumsQuantity()
        {
            var (controller, session) = Create();
            controller.AddOrder(1, 600);

            var result = controller.AddOrder(1, 400);

            Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(1000, GetCart(session).OrderDetails[1].Quantity);
        }

        [Fact]
        public void AddOrder_ExistingLineExceedsMax_ReturnsBadRequestAndKeepsQuantity()
        {
            var (controller, session) = Create();
            controller.AddOrder(1, 600);

            var result = controller.AddOrder(1, 401);

            Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(600, GetCart(session).OrderDetails[1].Quantity);
        }
    }
}
