using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceDeskClient.Tests.Mocks
{
    public class MockHttpMessageHandler : HttpMessageHandler
    {
        private readonly HttpResponseMessage _response;
        private readonly Exception _exception;

        public MockHttpMessageHandler(HttpResponseMessage response)
        {
            _response = response;
            _exception = null;
        }

        public MockHttpMessageHandler(Exception exception)
        {
            _exception = exception;
            _response = null;
        }

        public HttpRequestMessage Request { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Request = request;

            if (_exception != null)
                throw _exception;

            return await Task.FromResult(_response);
        }
    }
}