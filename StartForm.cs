namespace BeautySalonReviews;

public partial class StartForm : Form
{
    private const string AdminPassword = "admin123";

    public StartForm()
    {
        InitializeComponent();
    }

    private void userButton_Click(object? sender, EventArgs e)
    {
        using var form = new MainForm();
        form.ShowDialog();
    }

    private void adminButton_Click(object? sender, EventArgs e)
    {
        if (passwordTextBox.Text == AdminPassword)
        {
            passwordTextBox.Clear();

            using var form = new AdminForm();
            form.ShowDialog();
        }
        else
        {
            MessageBox.Show("Неверный пароль администратора.",
                "Ошибка входа",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            passwordTextBox.Clear();
            passwordTextBox.Focus();
        }
    }

    private void titleLabel_Click(object sender, EventArgs e)
    {

    }
}
