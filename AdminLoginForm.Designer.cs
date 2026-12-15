namespace BeautySalonReviews;

partial class AdminLoginForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label infoLabel = null!;
    private TextBox passwordTextBox = null!;
    private Button loginButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        infoLabel = new Label();
        passwordTextBox = new TextBox();
        loginButton = new Button();
        SuspendLayout();
        // 
        // infoLabel
        // 
        infoLabel.AutoSize = true;
        infoLabel.Location = new Point(25, 25);
        infoLabel.Name = "infoLabel";
        infoLabel.Size = new Size(190, 15);
        infoLabel.TabIndex = 0;
        infoLabel.Text = "Введите пароль администратора:";
        // 
        // passwordTextBox
        // 
        passwordTextBox.Location = new Point(28, 60);
        passwordTextBox.Name = "passwordTextBox";
        passwordTextBox.Size = new Size(240, 23);
        passwordTextBox.TabIndex = 1;
        passwordTextBox.UseSystemPasswordChar = true;
        // 
        // loginButton
        // 
        loginButton.BackColor = Color.FromArgb(255, 192, 255);
        loginButton.Location = new Point(28, 105);
        loginButton.Name = "loginButton";
        loginButton.Size = new Size(110, 32);
        loginButton.TabIndex = 2;
        loginButton.Text = "Войти";
        loginButton.UseVisualStyleBackColor = false;
        loginButton.Click += loginButton_Click;
        // 
        // AdminLoginForm
        // 
        AcceptButton = loginButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(192, 255, 255);
        ClientSize = new Size(300, 165);
        Controls.Add(infoLabel);
        Controls.Add(passwordTextBox);
        Controls.Add(loginButton);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AdminLoginForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Вход администратора";
        ResumeLayout(false);
        PerformLayout();
    }
}
