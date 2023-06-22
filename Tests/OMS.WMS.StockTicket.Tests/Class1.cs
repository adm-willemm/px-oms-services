using System.Linq;
using System.Collections.Generic;

using Microsoft.AspNetCore.Mvc;

using NUnit.Framework;

namespace OMS.WMS.StockTicket.Tests
{
    [TestFixture]
    public class StockTicketControllerTests
    {
        private StockTicketController _controller;

        [SetUp]
        public void Setup()
        {
            _controller = new StockTicketController();
        }

        [Test]
        public void Get_WhenCalled_ReturnsOkResult()
        {
            // Act
            var okResult = _controller.Get();

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(okResult.Result);
        }

        [Test]
        public void Get_WhenCalled_ReturnsAllItems()
        {
            // Act
            var okResult = _controller.Get().Result as OkObjectResult;

            // Assert
            var items = Assert.IsType<List<string>>(okResult.Value);
            Assert.AreEqual(2, items.Count);
        }

        [Test]
        public void GetById_UnknownIdPassed_ReturnsNotFoundResult()
        {
            // Act
            var notFoundResult = _controller.Get(999);

            // Assert
            Assert.IsInstanceOf<NotFoundResult>(notFoundResult.Result);
        }

        [Test]
        public void GetById_ExistingIdPassed_ReturnsOkResult()
        {
            // Act
            var okResult = _controller.Get(1);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(okResult.Result);
        }

        [Test]
        public void GetById_ExistingIdPassed_ReturnsRightItem()
        {
            // Act
            var okResult = _controller.Get(1).Result as OkObjectResult;

            // Assert
            Assert.AreEqual("value", okResult.Value);
        }

        [Test]
        public void Post_InvalidObjectPassed_ReturnsBadRequest()
        {
            // Act
            var badResponse = _controller.Post(null);

            // Assert
            Assert.IsInstanceOf<BadRequestResult>(badResponse);
        }

        [Test]
        public void Put_InvalidObjectPassed_ReturnsBadRequest()
        {
            // Act
            var badResponse = _controller.Put(1, null);

            // Assert
            Assert.IsInstanceOf<BadRequestResult>(badResponse);
        }

        [Test]
        public void Put_UnknownIdPassed_ReturnsNotFound()
        {
            // Act
            var notFoundResponse = _controller.Put(999, "value");

            // Assert
            Assert.IsInstanceOf<NotFoundResult>(notFoundResponse);
        }

        [Test]
        public void Delete_UnknownIdPassed_ReturnsNotFound()
        {
            // Act
            var notFoundResponse = _controller.Delete(999);

            // Assert
            Assert.IsInstanceOf<NotFoundResult>(notFoundResponse);
        }
    }
}
``
