using Microsoft.AspNetCore.Components;

namespace WebGUI.Services
{
    /// <summary>
    /// Ger NavigationService-klasserna (som skapas med new i ViewModels) tillgång
    /// till Blazors NavigationManager. Att byta sida motsvarar att öppna ett nytt
    /// WPF-fönster och stänga det aktiva.
    /// </summary>
    public static class WebNavigation
    {
        public static NavigationManager? Manager { get; set; }

        public static void Go(string relativeUrl)
        {
            Manager?.NavigateTo(relativeUrl);
        }
    }
}
