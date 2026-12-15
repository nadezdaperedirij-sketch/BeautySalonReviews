using BeautySalonReviews.Models;
using BeautySalonReviews.Services;

namespace BeautySalonReviews;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        datePicker.Value = DateTime.Today;
        datePicker.Enabled = false;
    }

    private void sendButton_Click(object? sender, EventArgs e)
    {
        string name = nameTextBox.Text.Trim();
        string comment = commentTextBox.Text.Trim();
        string category = categoryComboBox.Text;

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(comment) ||
            string.IsNullOrWhiteSpace(category))
        {
            MessageBox.Show("Заполните имя, категорию и текст отзыва.",
                "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (ratingNumeric.Value < 1 || ratingNumeric.Value > 5)
        {
            MessageBox.Show("Оценка должна быть от 1 до 5.");
            return;
        }

        var review = new Review
        {
            Name = name,
            Date = datePicker.Value.Date,
            Category = category,
            Rating = (int)ratingNumeric.Value,
            Comment = comment
        };

        try
        {
            List<Review> reviews = ReviewStorage.LoadReviews();
            reviews.Add(review);
            ReviewStorage.SaveReviews(reviews);

            MessageBox.Show("Спасибо! Ваш отзыв сохранён.",
                "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);

            nameTextBox.Clear();
            commentTextBox.Clear();
            categoryComboBox.SelectedIndex = -1;
            ratingNumeric.Value = 5;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось сохранить отзыв: " + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void adminButton_Click(object? sender, EventArgs e)
    {
        using var login = new AdminLoginForm();
        if (login.ShowDialog() == DialogResult.OK)
        {
            using var admin = new AdminForm();
            admin.ShowDialog();
        }
    }
}
