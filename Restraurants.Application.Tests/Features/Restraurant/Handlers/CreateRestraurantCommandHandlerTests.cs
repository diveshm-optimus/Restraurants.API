using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Restraurants.Application.Features.Restraurants.Command;
using Restraurants.Application.Features.Users;
using Restraurants.Application.Interfaces;
using Restraurants.Application.Interfaces.Repositories;
using Restraurants.Domain.Entities;

namespace Restraurants.Application.Features.Restraurants.Handlers.Tests
{
    public class CreateRestraurantCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ForValidCommand_ReturnsTrueIfCreated()
        {
            var loggerMock = new Mock<ILogger<CreateRestraurantCommandHandler>>();
            var mapperMock = new Mock<IMapper>();
            var restraurantRepoMock = new Mock<IRestraurantRepository>();
            var userContextMock = new Mock<IUserContext>();
            var command = new CreateRestraurantCommand();

            var restraurant = new Restraurant();
            mapperMock.Setup(m => m.Map<Restraurant>(command)).Returns(restraurant);
            restraurantRepoMock
                .Setup(r => r.CreateAsync(It.IsAny<Restraurant>()))
                .ReturnsAsync(true);
            var currentUser = new CurrentUser("owner-id", "testUser@gmail.com", [], null, null);

            userContextMock.Setup(u => u.GetCurrentUser()).Returns(currentUser);

            var commandHandler = new CreateRestraurantCommandHandler(loggerMock.Object, restraurantRepoMock.Object, mapperMock.Object!, userContextMock.Object);
            var result = await commandHandler.Handle(command, CancellationToken.None);

            result.Should().BeTrue();

            restraurant.OwnerId.Should().Be("owner-id");
            restraurantRepoMock.Verify(r => r.CreateAsync(restraurant), Times.Once());
        }
    }
}