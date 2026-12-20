namespace EStore.E2ETests;

public class WebFrontEndTests(AspireTestFixture fixture)
{
    [Fact]
    public async Task GetWebResourceRootReturnsOkStatusCode()
    {
        // Act
        using var response = await fixture.WebClient.GetAsync(
            "/",
            TestContext.Current.CancellationToken
        );

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
