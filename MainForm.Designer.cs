namespace BeautySalonReviews;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label titleLabel = null!;
    private Label nameLabel = null!;
    private TextBox nameTextBox = null!;
    private Label dateLabel = null!;
    private DateTimePicker datePicker = null!;
    private Label categoryLabel = null!;
    private ComboBox categoryComboBox = null!;
    private Label ratingLabel = null!;
    private NumericUpDown ratingNumeric = null!;
    private Label commentLabel = null!;
    private TextBox commentTextBox = null!;
    private Button sendButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        titleLabel = new Label();
        nameLabel = new Label();
        nameTextBox = new TextBox();
        dateLabel = new Label();
        datePicker = new DateTimePicker();
        categoryLabel = new Label();
        categoryComboBox = new ComboBox();
        ratingLabel = new Label();
        ratingNumeric = new NumericUpDown();
        commentLabel = new Label();
        commentTextBox = new TextBox();
        sendButton = new Button();
        ((System.ComponentModel.ISupportInitialize)ratingNumeric).BeginInit();
        SuspendLayout();
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Sylfaen", 20.25F, FontStyle.Bold | FontStyle.Italic);
        titleLabel.Location = new Point(72, 21);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(319, 35);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Отзывы салона красоты";
        // 
        // nameLabel
        // 
        nameLabel.AutoSize = true;
        nameLabel.Location = new Point(38, 78);
        nameLabel.Name = "nameLabel";
        nameLabel.Size = new Size(141, 15);
        nameLabel.TabIndex = 1;
        nameLabel.Text = "Ваше имя или никнейм:";
        // 
        // nameTextBox
        // 
        nameTextBox.Location = new Point(190, 74);
        nameTextBox.Name = "nameTextBox";
        nameTextBox.Size = new Size(230, 23);
        nameTextBox.TabIndex = 2;
        // 
        // dateLabel
        // 
        dateLabel.AutoSize = true;
        dateLabel.Location = new Point(38, 119);
        dateLabel.Name = "dateLabel";
        dateLabel.Size = new Size(35, 15);
        dateLabel.TabIndex = 3;
        dateLabel.Text = "Дата:";
        // 
        // datePicker
        // 
        datePicker.Format = DateTimePickerFormat.Short;
        datePicker.Location = new Point(190, 115);
        datePicker.Name = "datePicker";
        datePicker.Size = new Size(230, 23);
        datePicker.TabIndex = 4;
        // 
        // categoryLabel
        // 
        categoryLabel.AutoSize = true;
        categoryLabel.Location = new Point(38, 160);
        categoryLabel.Name = "categoryLabel";
        categoryLabel.Size = new Size(66, 15);
        categoryLabel.TabIndex = 5;
        categoryLabel.Text = "Категория:";
        // 
        // categoryComboBox
        // 
        categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        categoryComboBox.Items.AddRange(new object[] { "Сервис", "Качество услуги", "Скорость работы", "Общение с мастером" });
        categoryComboBox.Location = new Point(190, 156);
        categoryComboBox.Name = "categoryComboBox";
        categoryComboBox.Size = new Size(230, 23);
        categoryComboBox.TabIndex = 6;
        // 
        // ratingLabel
        // 
        ratingLabel.AutoSize = true;
        ratingLabel.Location = new Point(38, 202);
        ratingLabel.Name = "ratingLabel";
        ratingLabel.Size = new Size(80, 15);
        ratingLabel.TabIndex = 7;
        ratingLabel.Text = "Оценка (1–5):";
        // 
        // ratingNumeric
        // 
        ratingNumeric.Location = new Point(190, 198);
        ratingNumeric.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
        ratingNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        ratingNumeric.Name = "ratingNumeric";
        ratingNumeric.Size = new Size(70, 23);
        ratingNumeric.TabIndex = 8;
        ratingNumeric.Value = new decimal(new int[] { 5, 0, 0, 0 });
        // 
        // commentLabel
        // 
        commentLabel.AutoSize = true;
        commentLabel.Location = new Point(38, 244);
        commentLabel.Name = "commentLabel";
        commentLabel.Size = new Size(80, 15);
        commentLabel.TabIndex = 9;
        commentLabel.Text = "Текст отзыва:";
        // 
        // commentTextBox
        // 
        commentTextBox.Location = new Point(190, 240);
        commentTextBox.Multiline = true;
        commentTextBox.Name = "commentTextBox";
        commentTextBox.ScrollBars = ScrollBars.Vertical;
        commentTextBox.Size = new Size(230, 100);
        commentTextBox.TabIndex = 10;
        // 
        // sendButton
        // 
        sendButton.BackColor = Color.FromArgb(255, 192, 255);
        sendButton.Location = new Point(190, 360);
        sendButton.Name = "sendButton";
        sendButton.Size = new Size(140, 35);
        sendButton.TabIndex = 11;
        sendButton.Text = "Отправить отзыв";
        sendButton.UseVisualStyleBackColor = false;
        sendButton.Click += sendButton_Click;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(192, 255, 255);
        ClientSize = new Size(465, 475);
        Controls.Add(titleLabel);
        Controls.Add(nameLabel);
        Controls.Add(nameTextBox);
        Controls.Add(dateLabel);
        Controls.Add(datePicker);
        Controls.Add(categoryLabel);
        Controls.Add(categoryComboBox);
        Controls.Add(ratingLabel);
        Controls.Add(ratingNumeric);
        Controls.Add(commentLabel);
        Controls.Add(commentTextBox);
        Controls.Add(sendButton);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Салон красоты — отзывы";
        ((System.ComponentModel.ISupportInitialize)ratingNumeric).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
