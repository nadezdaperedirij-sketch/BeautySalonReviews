namespace BeautySalonReviews;

partial class StartForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label titleLabel = null!;
    private Label subtitleLabel = null!;
    private GroupBox loginGroupBox = null!;
    private Button userButton = null!;
    private Label passwordLabel = null!;
    private TextBox passwordTextBox = null!;
    private Button adminButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        titleLabel = new Label();
        subtitleLabel = new Label();
        loginGroupBox = new GroupBox();
        userButton = new Button();
        passwordLabel = new Label();
        passwordTextBox = new TextBox();
        adminButton = new Button();
        loginGroupBox.SuspendLayout();
        SuspendLayout();
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Sylfaen", 20.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
        titleLabel.Location = new Point(190, 58);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(213, 35);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Салон красоты ";
        titleLabel.Click += titleLabel_Click;
        // 
        // subtitleLabel
        // 
        subtitleLabel.AutoSize = true;
        subtitleLabel.Font = new Font("Segoe UI", 10F);
        subtitleLabel.Location = new Point(190, 93);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(211, 19);
        subtitleLabel.TabIndex = 1;
        subtitleLabel.Text = "Оценка качества обслуживания";
        // 
        // loginGroupBox
        // 
        loginGroupBox.Controls.Add(userButton);
        loginGroupBox.Controls.Add(passwordLabel);
        loginGroupBox.Controls.Add(passwordTextBox);
        loginGroupBox.Controls.Add(adminButton);
        loginGroupBox.Location = new Point(145, 125);
        loginGroupBox.Name = "loginGroupBox";
        loginGroupBox.Size = new Size(310, 165);
        loginGroupBox.TabIndex = 2;
        loginGroupBox.TabStop = false;
        loginGroupBox.Text = "Вход";
        // 
        // userButton
        // 
        userButton.BackColor = Color.FromArgb(255, 192, 255);
        userButton.Location = new Point(17, 25);
        userButton.Name = "userButton";
        userButton.Size = new Size(275, 28);
        userButton.TabIndex = 0;
        userButton.Text = "Войти как пользователь";
        userButton.UseVisualStyleBackColor = false;
        userButton.Click += userButton_Click;
        // 
        // passwordLabel
        // 
        passwordLabel.AutoSize = true;
        passwordLabel.Location = new Point(16, 68);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Size = new Size(146, 15);
        passwordLabel.TabIndex = 1;
        passwordLabel.Text = "Пароль администратора:";
        // 
        // passwordTextBox
        // 
        passwordTextBox.Location = new Point(17, 91);
        passwordTextBox.Name = "passwordTextBox";
        passwordTextBox.Size = new Size(275, 23);
        passwordTextBox.TabIndex = 2;
        passwordTextBox.UseSystemPasswordChar = true;
        // 
        // adminButton
        // 
        adminButton.BackColor = Color.FromArgb(255, 192, 255);
        adminButton.Location = new Point(17, 120);
        adminButton.Name = "adminButton";
        adminButton.Size = new Size(275, 28);
        adminButton.TabIndex = 3;
        adminButton.Text = "Войти как администратор";
        adminButton.UseVisualStyleBackColor = false;
        adminButton.Click += adminButton_Click;
        // 
        // StartForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(192, 255, 255);
        ClientSize = new Size(600, 440);
        Controls.Add(titleLabel);
        Controls.Add(subtitleLabel);
        Controls.Add(loginGroupBox);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "StartForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "⭐⭐⭐⭐⭐";
        loginGroupBox.ResumeLayout(false);
        loginGroupBox.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
