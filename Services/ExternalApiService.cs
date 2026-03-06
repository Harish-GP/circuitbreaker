namespace CircuitBreaker.Services
{
    public class ExternalApiService
    {
        private readonly HttpClient _client;

        public ExternalApiService(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("ExternalApi");
        }

        public async Task<string> GetDataAsync()
        {
            //var response = await _client.GetAsync("/data");
            Console.WriteLine("Calling external API...");
            var response = await _client.GetAsync("status/500");
            Console.WriteLine($"--> Received: {(int)response.StatusCode}");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }
    }
}
