using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using TetPee.Repository;
using TetPee.Repository.Entity;
using TetPee.Service.Cart;
using Xunit;

namespace TetPee.Service.Tests.Cart;

public class ServiceTests
{
    [Fact]
    public async Task AddProductToCart_WhenCartDoesNotExist_ShouldCreateCartAndAddProduct()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        //khởi tạo 1 Db mới chạy trên Ram để tránh ảnh hưởng đến dữ liệu thật khi test
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using (var contextSetup = new AppDbContext(options))
        {

            // Tạo sẵn 1 Giỏ hàng cho User này
            var existingCart = new Repository.Entity.Cart()
            {
                Id = Guid.NewGuid(),
                UserId = userId
            };
            contextSetup.Carts.Add(existingCart);

            // Tạo sẵn 1 Chi tiết giỏ hàng đã có 1 sản phẩm (để tí nữa cộng thêm 2 thành 3)
            var existingCartDetail = new CartDetail()
            {
                Id = Guid.NewGuid(),
                CartId = existingCart.Id,
                ProductId = productId,
                Quantity = 1 // Đã có sẵn 1 item
            };
            contextSetup.CartDetails.Add(existingCartDetail);

            // LƯU THAY ĐỔI: Dữ liệu lúc này đã nằm cố định trong RAM
            await contextSetup.SaveChangesAsync();
        }

        //Cấu Hình cho đối tượng
        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim("UserId", userId.ToString())
            }))
        };
        //Khởi tạo đối tượng giả
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);
        // định nghĩa hành vi cho đối tượng nếu ai đó gọi HttpContext thì ngay lặp tức trả ra httpContext
        using var dbContext = new AppDbContext(options);
        var service =
            new TetPee.Service.Cart.Service(dbContext, httpContextAccessorMock.Object); //khởi tạo 1 Service của Cart
        var request = new Request.AddProductToCartRequest
        {
            ProductId = productId,
            Quantity = 2
        };

        // Act
        await service.AddProductToCart(request);

        // Assert
        var cart = await dbContext.Carts.FirstOrDefaultAsync(x => x.UserId == userId);
        cart.Should().NotBeNull();

        var cartDetail = await dbContext.CartDetails.FirstOrDefaultAsync(x => x.CartId == cart!.Id);
        cartDetail.Should().NotBeNull();
        cartDetail!.ProductId.Should().Be(productId);
        cartDetail.Quantity.Should().Be(3);
    }
}