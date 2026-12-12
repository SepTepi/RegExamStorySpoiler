using NUnit.Framework;
using RegExam121226.DTO;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;

namespace RegExam121226
{
    public class Tests
    {
        private const string BaseUrl = "http://144.91.123.158:100";
        private const string UserName = "mytestuser123";
        private const string Password = "123456";
        private static RestClient client = null!;
        private static string? LastCreatedStoryId;

        [OneTimeSetUp]
        public async Task Authenticate()
        {
            var loginClient = new RestClient(BaseUrl);
            var loginRequest = new RestRequest("/api/User/Authentication", Method.Post);
            loginRequest.AddJsonBody(new
            {
                userName = UserName,
                password = Password
            });

            var loginResponse = await loginClient.ExecuteAsync<AuthenticationDTO>(loginRequest);

            Assert.That(loginResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK),
                $"Authentication failed: {loginResponse.Content}");
            Assert.That(loginResponse.Data!.AccessToken, Is.Not.Null.And.Not.Empty,
                "Authentication response data is null");

            client = new RestClient(new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(loginResponse.Data.AccessToken!)
            });
        }

        [OneTimeTearDown]
        public void DisposeClient()
        {
            client?.Dispose();
        }

        [Test, Order(1)]
        public async Task CreateStory_WithRequiredFields_ShouldSucceed()
        {
            var story = new StoryDTO
            {
                Title = "Test Story",
                Description = "Test story description"
            };

            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(story);

            var response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.StoryId, Is.Not.Null.And.Not.Empty);
            Assert.That(response.Data.Msg, Is.EqualTo("Successfully created!"));

            LastCreatedStoryId = response.Data.StoryId;
        }

        [Test, Order(2)]
        public async Task EditStory_ShouldSucceed()
        {
            var changes = new StoryDTO
            {
                Title = "Edited Story",
                Description = "Edited story description"
            };

            var request = new RestRequest($"/api/Story/Edit/{LastCreatedStoryId}", Method.Put);
            request.AddJsonBody(changes);

            var response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data!.Msg, Is.EqualTo("Successfully edited"));
        }

        [Test, Order(3)]
        public async Task GetAllStories_ShouldReturnNonEmptyArray()
        {
            var request = new RestRequest("/api/Story/All", Method.Get);

            var response = await client.ExecuteAsync<List<StoryDTO>>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null.And.Not.Empty);
        }

        [Test, Order(4)]
        public async Task DeleteStory_ShouldSucceed()
        {
            var request = new RestRequest($"/api/Story/Delete/{LastCreatedStoryId}", Method.Delete);

            var response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data!.Msg, Is.EqualTo("Deleted successfully!"));
        }

        [Test, Order(5)]
        public async Task CreateStory_WithoutRequiredFields_ShouldReturnBadRequest()
        {
            var incomplete = new StoryDTO();

            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(incomplete);

            var response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test, Order(6)]
        public async Task EditNonExistingStory_ShouldReturnNotFound()
        {
            string fakeId = "non-existing-id-123";

            var changes = new StoryDTO
            {
                Title = "Does not matter",
                Description = "Does not matter"
            };

            var request = new RestRequest($"/api/Story/Edit/{fakeId}", Method.Put);
            request.AddJsonBody(changes);

            var response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(response.Data!.Msg, Is.EqualTo("No spoilers..."));
        }

        [Test, Order(7)]
        public async Task DeleteNonExistingStory_ShouldReturnBadRequest()
        {
            string fakeId = "non-existing-id-123";

            var request = new RestRequest($"/api/Story/Delete/{fakeId}", Method.Delete);

            var response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Data!.Msg, Is.EqualTo("Unable to delete this story spoiler!"));
        }
    }
}
