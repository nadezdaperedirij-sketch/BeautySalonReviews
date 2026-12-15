namespace BeautySalonReviews;

public partial class AdminLoginForm : Form
{
    private const string AdminPassword = "admin123";

    public AdminLoginForm()
    {
        InitializeComponent();
    }

    private void loginButton_Click(object? sender, EventArgs e)
    {
        if (passwordTextBox.Text == AdminPassword)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            MessageBox.Show("Неверный пароль.", "Ошибка входа",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            passwordTextBox.Clear();
            passwordTextBox.Focus();
        }
    }
}
