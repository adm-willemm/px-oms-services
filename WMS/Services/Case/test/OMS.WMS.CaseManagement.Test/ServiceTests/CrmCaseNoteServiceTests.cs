using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;

namespace OMS.WMS.CaseManagement.ServiceTests;

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Moq;
using OMS.WMS.Data;
using Xunit;

public class CrmCaseNoteServiceTests
{
    private readonly Mock<IRepositoryService<CRMCaseNote>> _mockCaseNoteRepository;
    private readonly Mock<OMSWMSDbContext> _omsWMSDbContext;
    private readonly CrmCaseNoteService _crmCaseNoteService;

    public CrmCaseNoteServiceTests()
    {
        _mockCaseNoteRepository = new Mock<IRepositoryService<CRMCaseNote>>();
        _omsWMSDbContext = new Mock<OMSWMSDbContext>();
        _crmCaseNoteService = new CrmCaseNoteService(_mockCaseNoteRepository.Object, _omsWMSDbContext.Object);
    }

    [Fact]
    public async Task AddCaseNoteAsync_ShouldReturnSpResponse()
    {
        _mockCaseNoteRepository.Setup(repo => repo.CreateAsync(It.IsAny<CRMCaseNote>()))
                               .ReturnsAsync(1);

        // Act
        var result = await _crmCaseNoteService.AddCaseNoteAsync(new CRMCaseNote());

        // Assert
        Assert.NotNull(result);
        // Add more assertions based on your specific scenario
    }

    [Fact]
    public async Task UpdateCaseNoteAsync_ShouldReturnSpResponse()
    {
        _mockCaseNoteRepository.Setup(repo => repo.UpdateEntityAsync(It.IsAny<CRMCaseNote>()))
                               .ReturnsAsync(true);

        // Act
        var result = await _crmCaseNoteService.UpdateCaseNoteAsync(new CRMCaseNote());

        // Assert
        Assert.NotNull(result);
        // Add more assertions based on your specific scenario
    }

    [Fact]
    public async Task DeleteCaseNoteAsync_ShouldReturnSpResponse()
    {
        _mockCaseNoteRepository.Setup(repo => repo.UpdateEntityAsync(It.IsAny<CRMCaseNote>()))
                               .ReturnsAsync(true);

        // Act
        var result = await _crmCaseNoteService.DeleteCaseNoteAsync(new CRMCaseNote());

        // Assert
        Assert.NotNull(result);
        // Add more assertions based on your specific scenario
    }

    [Fact]
    public async Task GetCaseNoteByIdAsync_ShouldReturnCRMCaseNote()
    {
        _mockCaseNoteRepository.Setup(repo => repo.GetSingleAsync(It.IsAny<Expression<Func<CRMCaseNote, bool>>>(), It.IsAny<bool>(), default))
                               .ReturnsAsync(new CRMCaseNote { /* mock your data here */ });

        // Act
        var result = await _crmCaseNoteService.GetCaseNoteByIdAsync(Guid.NewGuid());

        // Assert
        Assert.NotNull(result);
        // Add more assertions based on your specific scenario
    }

    [Fact]
    public async Task GetCaseNotesByCaseIdAsync_ShouldReturnListOfCRMCaseNote()
    {
        _mockCaseNoteRepository.Setup(repo => repo.GetAsync(
                                                    It.IsAny<Expression<Func<CRMCaseNote, bool>>>(),
                                                    It.IsAny<Func<IQueryable<CRMCaseNote>, IQueryable<CRMCaseNote>>>(),
                                                    It.IsAny<Expression<Func<CRMCaseNote, object>>>()
                                                ))
                .ReturnsAsync(new List<CRMCaseNote> { /* mock your data here */ });

        // Act
        var result = await _crmCaseNoteService.GetCaseNotesByCaseIdAsync(Guid.NewGuid());

        // Assert
        Assert.NotNull(result);
        // Add more assertions based on your specific scenario
    }
}
