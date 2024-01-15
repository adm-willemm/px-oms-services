
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Filters;
using MapsterMapper;
using MediatR;
using Moq;
using OMS.WMS.Data;
using OMS.WMS.Services.StockTicketService;
using OMS.WMS.StockTicket.Api.Controllers;
using System.Linq.Expressions;
using BuildingBlocks.Domain.Models.Request;
using BuildingBlocks.Domain.Models.Response;
using Microsoft.Extensions.Configuration;

namespace OMS.WMS.StockTicket.Test.ControllerTests;

public partial class StockTicketControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly Mock<IConfiguration> _mockConfig;
    private readonly Mock<IStockTicketService> _serviceMock;
    private readonly StockTicketController _stockTicketController;
    private readonly IMapper _mapper;

    public StockTicketControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _mockConfig = new Mock<IConfiguration>();
        _serviceMock = new Mock<IStockTicketService>();
        _stockTicketController = new StockTicketController(_mediatorMock.Object, _mockConfig.Object);       
    }

    [Fact]
    public async Task GetStockTicketByJobCardId_Successful()
    {
        var returnType = new BuildingBlocks.Domain.Entities.StockTicket()
        {
            Id = Guid.NewGuid(),
            StockTicketTypeId = 1,
            StockTicketStatusId = 2,
            Description = "Test Description",
            TrackingNo = "123456789",
            TicketNo = "TICKET-001",
            HashId = "ABC123",
            FromWarehouseId = Guid.NewGuid(),
            ToWarehouseId = Guid.NewGuid(),
            Notes = "Some notes for testing",
            ParentId = Guid.NewGuid(),
            IsDeleted = false,
            IsActive = true,
            Created = DateTimeOffset.Now,
            CreatedBy = Guid.NewGuid(),
            Modified = DateTimeOffset.Now.AddMinutes(30),
            ModifiedBy = Guid.NewGuid()
        };

        _serviceMock.Setup(m => m.GetAsync(It.IsAny<Guid>(), default(CancellationToken)))
            .ReturnsAsync((Guid id, CancellationToken token) =>
            {
                return returnType;
            });

        // Act
        var result = await _stockTicketController.GetStockTicketByJobCardId(default);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task GetStockTicket_Successful()
    {
        var returnType = new  BuildingBlocks.Domain.Entities.StockTicket()
        {
            Id = Guid.NewGuid(),
            StockTicketTypeId = 1,
            StockTicketStatusId = 2,
            Description = "Test Description",
            TrackingNo = "123456789",
            TicketNo = "TICKET-001",
            HashId = "ABC123",
            FromWarehouseId = Guid.NewGuid(),
            ToWarehouseId = Guid.NewGuid(),
            Notes = "Some notes for testing",
            ParentId = Guid.NewGuid(),
            IsDeleted = false,
            IsActive = true,
            Created = DateTimeOffset.Now,
            CreatedBy = Guid.NewGuid(),
            Modified = DateTimeOffset.Now.AddMinutes(30),
            ModifiedBy = Guid.NewGuid()
        };

        _serviceMock.Setup(m => m.GetAsync(It.IsAny<Guid>(), default(CancellationToken)))
            .ReturnsAsync((Guid id, CancellationToken token) =>
            {
                return returnType;
            });

        var filter = new GetStockTicketsRequest();

        // Act
        var result = await _stockTicketController.GetStockTickets(filter, default);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task PostStockTicket_Successful()
    {
        // Arrange
        StockTicketDto request = new StockTicketDto
        {
            Id = Guid.NewGuid(),
            StockTicketTypeId = 1,
            StockTicketStatusId = 2,
            Description = "Test Description",
            TrackingNo = "123456789",
            TicketNo = "TICKET-001",
            HashId = "ABC123",
            FromWarehouseId = Guid.NewGuid(),
            ToWarehouseId = Guid.NewGuid(),
            Notes = "Some notes for testing",
            ParentId = Guid.NewGuid(),
            IsDeleted = false,
            IsActive = true,
            Created = DateTimeOffset.Now,
            CreatedBy = Guid.NewGuid(),
            Modified = DateTimeOffset.Now.AddMinutes(30),
            ModifiedBy = Guid.NewGuid()
        };

        _serviceMock.Setup(m => m.UpdateAsync(It.IsAny<BuildingBlocks.Domain.Entities.StockTicket>(), default(CancellationToken)))
          .ReturnsAsync((Guid id, CancellationToken token) =>
          {
              return true;
          });

        // Act
        var result = await _stockTicketController.CreateStockTicket(request);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task PutStockTicket_Successful()
    {
        // Arrange
        StockTicketDto request = new StockTicketDto
        {
            Id = Guid.NewGuid(),
            StockTicketTypeId = 1,
            StockTicketStatusId = 2,
            Description = "Test Description",
            TrackingNo = "123456789",
            TicketNo = "TICKET-001",
            HashId = "ABC123",
            FromWarehouseId = Guid.NewGuid(),
            ToWarehouseId = Guid.NewGuid(),
            Notes = "Some notes for testing",
            ParentId = Guid.NewGuid(),
            IsDeleted = false,
            IsActive = true,
            Created = DateTimeOffset.Now,
            CreatedBy = Guid.NewGuid(),
            Modified = DateTimeOffset.Now.AddMinutes(30),
            ModifiedBy = Guid.NewGuid()
        };

        _serviceMock.Setup(m => m.UpdateAsync(It.IsAny<BuildingBlocks.Domain.Entities.StockTicket>(), default(CancellationToken)))
            .ReturnsAsync((Guid id, CancellationToken token) =>
            {
                return true;
            });

        // Act
        var result = await _stockTicketController.UpdateStockTicket(request);

        // Assert
        Assert.NotNull(result);
        // Add more assertions based on the expected behavior.
    }

    [Fact]
    public async Task DeleteStockTicket_Successful()
    {
        // Arrange
        var stockTicketId = Guid.NewGuid(); // Replace with a valid stock ticket ID.

        _serviceMock.Setup(m => m.DeleteAsync(It.IsAny<Guid>(), default(CancellationToken)))
          .ReturnsAsync((Guid id, CancellationToken token) =>
          {
              return true;
          });
        // Act
        var result = await _stockTicketController.DeleteStockTicket(stockTicketId);

        // Assert
        Assert.NotNull(result);
        // Add more assertions based on the expected behavior.
    }
}