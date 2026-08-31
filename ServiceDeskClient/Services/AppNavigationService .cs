using System;

namespace ServiceDeskClient.Services
{
    public class AppNavigationService
    {
        public event Action<object> Navigated;

        public void NavigateTo(object viewModel)
        {
            Navigated?.Invoke(viewModel);
        }
    }
}