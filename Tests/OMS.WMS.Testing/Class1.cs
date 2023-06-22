using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using NUnit.Framework;

namespace OMS.WMS.Testing;


//[TestClass]
//public class CRUDControllerTests
//{
//    private readonly CancellationToken token = CancellationToken.None;
//    private readonly WorkflowDto workflowDto;
//    private readonly CRUDController sut;
//    private readonly Mock<Services.Workflow.IWorkflowService> repository;
//    private readonly Guid id = Guid.NewGuid();

//    public CRUDControllerTests()
//    {
//        this.workflowDto = new Models.WorkflowDto
//        {
//            Id = this.id,
//            WarehouseId = Guid.NewGuid(),
//            WorkflowTypeId = 1,
//            StepName = "Step 1",
//            FromStatusId = 1,
//            Action = "Action 1",
//            ToStatusId = 2,
//            RequireApproval = false,
//            IsActive = true,
//            Created = DateTimeOffset.Now,
//            CreatedBy = Guid.NewGuid(),
//            Modified = DateTimeOffset.Now,
//            ModifiedBy = Guid.NewGuid(),
//            FromStatus = new WorkflowStatusDto(),
//            StockTicketWorkflow = new StockTicketWorkflowDto(),
//            ToStatus = new WorkflowStatusDto(),
//            Warehouse = new WarehouseDto(),
//            WorkflowType = new WorkflowTypeDto()
//        };
//        this.repository = new Mock<Services.Workflow.IWorkflowService>();
//        this.sut = new CRUDController(this.repository.Object);
//    }

//    [TestMethod]
//    public async Task Get_ReturnsSuccess()
//    {
//        this.repository.Setup(x => x.GetAllAsync(token)).ReturnsAsync(new List<Models.WorkflowDto>
//    {
//        this.workflowDto
//    });

//        var result = await this.sut.Get(token);

//        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
//    }

//    [TestMethod]
//    public async Task GetWithId_ReturnsSuccess()
//    {
//        this.repository.Setup(x => x.GetAsync(this.id, token)).ReturnsAsync(this.workflowDto);

//        var result = await this.sut.Get(this.id, token);

//        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
//    }

//    [TestMethod]
//    public async Task Post_ReturnsAccepted()
//    {
//        this.repository.Setup(x => x.InsertAsync(this.workflowDto, token)).ReturnsAsync(this.id);
//        this.repository.Setup(x => x.GetAsync(this.id, token)).ReturnsAsync(this.workflowDto);

//        var result = await this.sut.Post(this.workflowDto, token);

//        Assert.IsInstanceOfType(result, typeof(AcceptedResult));
//    }

//    //[TestMethod]
//    //public async Task Put_ReturnsAccepted()
//    //{
//    //    this.repository.Setup(x => x.UpdateAsync(this.workflowDto)).ReturnsAsync(true);
//    //    this.repository.Setup(x => x.GetAsync(
//    [TestMethod]
//    public async Task Put_ValidData_ReturnsAcceptedResult()
//    {
//        // Arrange
//        var workflow = new WorkflowDto
//        {
//            Id = Guid.NewGuid(),
//            WarehouseId = Guid.NewGuid(),
//            WorkflowTypeId = 1,
//            StepName = "Step 1",
//            FromStatusId = 1,
//            Action = "Action 1",
//            ToStatusId = 2,
//            RequireApproval = true,
//            IsActive = true,
//            Created = DateTimeOffset.UtcNow,
//            CreatedBy = Guid.NewGuid(),
//            Modified = DateTimeOffset.UtcNow,
//            ModifiedBy = Guid.NewGuid(),
//        };

//        // Configure the mock IWorkflowService to return true when UpdateAsync is called
//        _repository.UpdateAsync(workflow).Returns(Task.FromResult(true));

//        // Act
//        var result = await _controller.Put(1, workflow);

//        // Assert
//        Assert.IsInstanceOfType(result, typeof(AcceptedResult));
//    }

//    [TestMethod]
//    public async Task Put_InvalidData_ReturnsBadRequestResult()
//    {
//        // Arrange
//        var workflow = new WorkflowDto
//        {
//            Id = Guid.NewGuid(),
//            WarehouseId = Guid.NewGuid(),
//            WorkflowTypeId = 1,
//            StepName = "Step 1",
//            FromStatusId = 1,
//            Action = "Action 1",
//            ToStatusId = 2,
//            RequireApproval = true,
//            IsActive = true,
//            Created = DateTimeOffset.UtcNow,
//            CreatedBy = Guid.NewGuid(),
//            Modified = DateTimeOffset.UtcNow,
//            ModifiedBy = Guid.NewGuid(),
//        };

//        // Configure the mock IWorkflowService to return false when UpdateAsync is called
//        _repository.UpdateAsync(workflow).Returns(Task.FromResult(false));

//        // Act
//        var result = await _controller.Put(1, workflow);

//        // Assert
//        Assert.IsInstanceOfType(result, typeof(BadRequestResult));
//    }
//}
