using BeautySalonReviews.Models;
using BeautySalonReviews.Services;

namespace BeautySalonReviews;

public partial class AdminForm : Form
{
    private List<Review> allReviews = new();

    public AdminForm()
    {
        InitializeComponent();
        categoryFilterComboBox.SelectedIndex = 0;
        ratingFilterComboBox.SelectedIndex = 0;
        LoadAndShowReviews();
    }

    private void LoadAndShowReviews()
    {
        allReviews = ReviewStorage.LoadReviews();
        ShowReviews();
        ShowStatistics();
    }

    private void ShowReviews()
    {
        var filtered = ReviewStatistics.FilterReviews(
            allReviews, categoryFilterComboBox.Text, ratingFilterComboBox.Text);

        reviewsGrid.DataSource = null;
        reviewsGrid.DataSource = filtered.Select(r => new
        {
            Имя = r.Name,
            Дата = r.Date.ToShortDateString(),
            Категория = r.Category,
            Оценка = r.Rating,
            Отзыв = r.Comment
        }).ToList();
    }

    private void ShowStatistics()
    {
        averageLabel.Text = allReviews.Count == 0
            ? "Средняя оценка: пока нет отзывов"
            : $"Средняя оценка: {ReviewStatistics.CalculateAverage(allReviews):F2}";

        categoryStatsTextBox.Text =
            ReviewStatistics.BuildCategoryStatistics(allReviews);

        var critical = allReviews.Where(r => r.Rating <= 2).ToList();
        criticalTextBox.Text = critical.Count == 0
            ? "Критических отзывов нет."
            : string.Join(Environment.NewLine,
                critical.Select(r => $"{r.Date:d} | {r.Name} | {r.Rating}/5 | {r.Comment}"));
    }

    private void filterButton_Click(object? sender, EventArgs e) => ShowReviews();

    private void refreshButton_Click(object? sender, EventArgs e) => LoadAndShowReviews();
}
