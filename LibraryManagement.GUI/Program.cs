namespace LibraryManagement.GUI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        using LoginForm loginForm = new LoginForm();

        if (loginForm.ShowDialog() == DialogResult.OK &&
            loginForm.LoggedInAccount != null)
        {
            Application.Run(new MainForm(loginForm.LoggedInAccount));
        }
    }
}