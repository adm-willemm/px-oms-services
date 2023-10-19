using AutoMapper;
using BuildingBlocks.Domain.Models;
using MediatR;
using Moq;
using OMS.WMS.Data;
using OMS.WMS.Services.StockTicketService;
using OMS.WMS.StockTicket.Api.Controllers;
using System.Linq.Expressions;

namespace OMS.WMS.StockTicket.Test.ControllerTests;

public partial class StockTicketControllerTests
{

    private readonly Mock<IStockTicketService> _serviceMock;
    private readonly StockTicketController _stockTicketController;
    private readonly IMapper _mapper;

    public StockTicketControllerTests()
    {
        _serviceMock = new Mock<IStockTicketService>();
        
  
       _stockTicketController = new StockTicketController(_mapper,_serviceMock.Object);

    }

    [Fact]
    public async Task CreateCompanyBranch_Successful()
    {
     
        var request = new BuildingBlocks.Domain.Entities.StockTicket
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



       // _serviceMock.Setup(m => m.GetAllAsync(default))
        //    .ReturnsAsync(request);

        // Act
        // Act
        var result = await _stockTicketController.GetAll(default);


        // Assert
        Assert.NotNull(result);
      
 
    }
 
 
}