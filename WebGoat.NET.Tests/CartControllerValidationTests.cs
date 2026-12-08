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
    
    // private sealed class TestSession : ISession
    // {
    //     private readonly Dictionary<string, byte[]> values = new();

    //     public IEnumerable<string> Keys => values.Keys;
    //     public string Id => "test-session";
    //     public bool IsAvailable => true;

    //     public void Clear() => values.Clear();
    //     public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    //     public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    //     public void Remove(string key) => values.Remove(key);
    //     public void Set(string key, byte[] value) => values[key] = value;

    //     public bool TryGetValue(string key, out byte[] value)
    //     {
    //         return values.TryGetValue(key, out value!);
    //     }
    // }
}
