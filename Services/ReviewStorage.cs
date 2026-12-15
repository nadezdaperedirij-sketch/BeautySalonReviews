using System.Text.Json;
using BeautySalonReviews.Models;

namespace BeautySalonReviews.Services;

public static class ReviewStorage
{
    // Файл находится рядом с запускаемой программой.
    private static readonly string FilePath =
        Path.Combine(AppContext.BaseDirectory, "reviews.json");

    public static List<Review> LoadReviews()
    {
        if (!File.Exists(FilePath))
            return new List<Review>();

        try
        {
            string json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<Review>>(json) ?? new List<Review>();
        }
        catch
        {
            MessageBox.Show("Не удалось прочитать файл отзывов. Будет открыт пустой список.",
                "Ошибка файла", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return new List<Review>();
        }
    }

    public static void SaveReviews(List<Review> reviews)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(reviews, options);
        File.WriteAllText(FilePath, json);
    }
}
