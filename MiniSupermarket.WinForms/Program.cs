namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            while (true)
            {
                using var login = new FormLogin();
                if (login.ShowDialog() != DialogResult.OK) break;

                using var shell = new FormMainShell();
                if (shell.ShowDialog() != DialogResult.Retry) break; // Retry = đăng xuất
            }
        }
    }
}