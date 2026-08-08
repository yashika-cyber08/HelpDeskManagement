using HelpDesk.Api.Controllers;
using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace HelpDesk.Tests
{
    public class TicketsControllerTests
    {
        [Fact]
        public async Task GetAllTickets_ReturnsOkWithList()
        {
            // Arrange
            var mockRepo = new Mock<ITicketRepository>();
            mockRepo.Setup(r => r.GetAllTicketsAsync())
                .ReturnsAsync(new List<Ticket>
                {
                    new Ticket { Id = 1, Title = "Test", Priority = "Low", Status = "Open", RaisedBy = "A" }
                });

            var controller = new TicketsController(mockRepo.Object);

            // Act
            var result = await controller.GetAllTickets();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var tickets = Assert.IsType<List<Ticket>>(okResult.Value);
            Assert.Single(tickets);
        }

        [Fact]
        public async Task GetTicketById_NotFound_Returns404()
        {
            var mockRepo = new Mock<ITicketRepository>();
            mockRepo.Setup(r => r.GetTicketByIdAsync(It.IsAny<int>()))
                .ThrowsAsync(new KeyNotFoundException("not found"));

            var controller = new TicketsController(mockRepo.Object);

            var result = await controller.GetTicketById(1);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }
    }
}