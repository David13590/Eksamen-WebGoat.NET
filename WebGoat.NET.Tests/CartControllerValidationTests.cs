using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WebGoatCore;
using WebGoatCore.Controllers;
using WebGoatCore.Data;
using WebGoatCore.Models;
using Xunit;

namespace WebGoat.NET.Tests;

public class CartControllerValidationTests
{
    //Test for quantity that is zero
    [Fact]
    public void AddOrder_WhenQuantityIsZero_RedirectsToProductDetails()
    {
        //arrange
        var controller = new CartController(null!);
        //act
        var result = controller.AddOrder(productId: 52, quantity: 0);
        //assert
        Assert.IsType<RedirectToActionResult>(result);
    }

    //Test for negative quantity
    [Fact]
    public void AddOrder_WhenQuantityIsNegative_RedirectsToProductDetails()
    {   
        //arrange
        var controller = new CartController(null!);
        //act
        var result = controller.AddOrder(productId: 52, quantity: -1);
        //assert
        Assert.IsType<RedirectToActionResult>(result);
    }

    //Test for quantity that exceeds the maximum allowed per product line (1000)
    [Fact]
    public void AddOrder_WhenFirstQuantityExceedsLimit_ReturnsBadRequest()
    {
        //arrange
        var controller = new CartController(null!);
        //act
        var result = controller.AddOrder(productId: 52, quantity: 1001);
        //assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    //Test for total quantity that exceeds the maximum allowed per product line (1000)
    [Fact]
    public void AddOrder_WhenTotalQuantityExceedsLimit_ReturnsBadRequestAndKeepsCartUnchanged()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<NorthwindContext>()
            .UseSqlite(connection)
            .Options;

        using var context = new NorthwindContext(options);
        context.Database.EnsureCreated();

        context.Categories.Add(new Category
        {
            CategoryId = 1,
            CategoryName = "Testkategori"
        });
        context.Suppliers.Add(new Supplier
        {
            SupplierId = 1,
            CompanyName = "Testleverandør",
            ContactName = "Testkontakt"
        });
        context.SaveChanges();

        var product = new Product
        {
            ProductId = 52,
            ProductName = "Testprodukt",
            CategoryId = 1,
            SupplierId = 1,
            QuantityPerUnit = "1 stk.",
            UnitPrice = 7.00
        };
        context.Products.Add(product);
        context.SaveChanges();

        var session = new TestSession();
        var cart = new Cart();
        cart.OrderDetails.Add(product.ProductId, new OrderDetail
        {
            ProductId = product.ProductId,
            // A plain product object avoids EF navigation properties in the
            // JSON value that is stored in the test session.
            Product = new Product
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                QuantityPerUnit = product.QuantityPerUnit,
                UnitPrice = product.UnitPrice
            },
            Quantity = 800,
            UnitPrice = product.UnitPrice
        });
        session.Set("Cart", cart);

        var httpContext = new DefaultHttpContext
        {
            Session = session
        };
        var controller = new CartController(new ProductRepository(context))
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            }
        };

        var result = controller.AddOrder(productId: product.ProductId, quantity: 201);

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.True(session.TryGet<Cart>("Cart", out var unchangedCart));
        Assert.NotNull(unchangedCart);
        Assert.Equal((short)800, unchangedCart.OrderDetails[product.ProductId].Quantity);
    }

    private sealed class TestSession : ISession
    {
        private readonly Dictionary<string, byte[]> values = new();

        public IEnumerable<string> Keys => values.Keys;
        public string Id => "test-session";
        public bool IsAvailable => true;

        public void Clear() => values.Clear();
        public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public void Remove(string key) => values.Remove(key);
        public void Set(string key, byte[] value) => values[key] = value;

        public bool TryGetValue(string key, out byte[] value)
        {
            return values.TryGetValue(key, out value!);
        }
    }
}
