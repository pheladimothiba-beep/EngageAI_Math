using EngageAI_Math.Views;
using Microsoft.Extensions.DependencyInjection;

namespace EngageAI_Math
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new MainTabbedPage(); // Use tabbed navigation
        }
    }
}