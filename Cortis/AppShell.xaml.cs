
using Microsoft.Maui.Controls;

namespace Cortis
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(
                nameof(PracticePage),
                typeof(PracticePage));
        }
    }
}
