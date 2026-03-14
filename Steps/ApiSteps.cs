using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;

namespace ApiAutomationProject.Steps
{
    [Binding]
    public class ApiSteps
    {
        private RestClient _client;
        private RestRequest _request;
        private RestResponse _response;

        private string _endpoint;

        [Given(@"I have the API endpoint ""(.*)""")]
        public void GivenIHaveTheApiEndpoint(string endpoint)
        {
            _endpoint = endpoint;
            _client = new RestClient();
        }

        [When(@"I send a GET request")]
        public void WhenISendAGETRequest()
        {
            _request = new RestRequest(_endpoint, Method.Get);
            _response = _client.Execute(_request);
        }

        [Then(@"the response status should be (.*)")]
        public void ThenTheResponseStatusShouldBe(int statusCode)
        {
            Assert.AreEqual(statusCode, (int)_response.StatusCode);
        }
    }
}