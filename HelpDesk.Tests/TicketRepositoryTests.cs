using HelpDesk.Api.Data;
using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HelpDesk.Tests
{
    public class TicketRepositoryTests
    {
        private HelpDeskDbContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<HelpDeskDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new HelpDeskDbContext(options);
        }

        [Fact]
        public async Task CreateTicketAsync_AddsTicket_ReturnsGeneratedId()
        {
            var context = GetInMemoryContext();
            var repository = new TicketRepository(context);
            var ticket = new Ticket
            {
                Title = "Printer not working",
                Description = "Office printer is jammed",
                Priority = "Medium",
                Status = "Open",
                RaisedBy = "John Doe"
            };

            var id = await repository.CreateTicketAsync(ticket);

            Assert.True(id > 0);
            Assert.Equal(1, await context.Tickets.CountAsync());
        }

        [Fact]
        public async Task GetTicketByIdAsync_TicketDoesNotExist_ThrowsKeyNotFoundException()
        {
            var context = GetInMemoryContext();
            var repository = new TicketRepository(context);

            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => repository.GetTicketByIdAsync(999));
        }

        [Fact]
        public async Task GetTicketsByStatusAsync_ReturnsOnlyMatchingTickets()
        {
            var context = GetInMemoryContext();
            var repository = new TicketRepository(context);

            await repository.CreateTicketAsync(new Ticket { Title = "A", Description = "d", Priority = "Low", Status = "Open", RaisedBy = "X" });
            await repository.CreateTicketAsync(new Ticket { Title = "B", Description = "d", Priority = "Low", Status = "Closed", RaisedBy = "Y" });

            var result = await repository.GetTicketsByStatusAsync("Open");

            Assert.Single(result);
            Assert.Equal("A", result[0].Title);
        }

        [Fact]
        public async Task DeleteTicketAsync_RemovesTicket()
        {
            var context = GetInMemoryContext();
            var repository = new TicketRepository(context);
            var id = await repository.CreateTicketAsync(new Ticket { Title = "Temp", Description = "d", Priority = "Low", Status = "Open", RaisedBy = "X" });

            await repository.DeleteTicketAsync(id);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => repository.GetTicketByIdAsync(id));
        }
    }
}