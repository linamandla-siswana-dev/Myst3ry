// Group 23
// Hlabisa, Kamogelo
// Siswana, Linamandla
// Mukhumeni, Mulanga
// Nemudivhisho, Phumudzo
// Kese, Sikelela
// Dyam, Somila

namespace Myst3ry
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell()) { Title = "Myst3ry" };
        }
    }
}
