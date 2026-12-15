using Agenda.IntegrationTests.Infrastructure;

namespace Agenda.IntegrationTests;

[Collection(ApiCollection.Name)]
public class OutboxTests(ApiFactory factory)
{
    [Fact]
    public async Task ContactEvents_ShouldBePublishedExactlyOnce()
    {
        var client = await factory.CreateAuthenticatedClientAsync();
        var contactId = await client.CreateContactAsync("Marina Duarte", "marina@exemplo.com", "11988887777");
        await client.DeleteAsync($"api/v1/contacts/{contactId}");

        await factory.PublishOutboxAsync();
        await factory.PublishOutboxAsync();

        PublishedEventsOf(contactId).Should().Equal("contact.created", "contact.deleted");
    }

    [Fact]
    public async Task ContactEvents_ShouldStayPendingUntilTheBrokerAcceptsThem()
    {
        var client = await factory.CreateAuthenticatedClientAsync();
        await factory.PublishOutboxAsync();
        var contactId = await client.CreateContactAsync("Bruno Carvalho", "bruno@exemplo.com", "21996320187");

        factory.EventBus.FailNextPublish();
        var failedAttempt = factory.PublishOutboxAsync;

        await failedAttempt.Should().ThrowAsync<InvalidOperationException>();
        PublishedEventsOf(contactId).Should().BeEmpty();

        await factory.PublishOutboxAsync();

        PublishedEventsOf(contactId).Should().Equal("contact.created");
    }

    private IEnumerable<string> PublishedEventsOf(Guid contactId) =>
        factory.EventBus.Published
            .Where(message => message.Payload.Contains(contactId.ToString()))
            .Select(message => message.Name);
}
