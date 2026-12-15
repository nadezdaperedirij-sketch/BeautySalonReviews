using BeautySalonReviews.Models;

namespace BeautySalonReviews.Services;

public static class ReviewStatistics
{
    public static double CalculateAverage(IEnumerable<Review> reviews)
    {
        var list = reviews.ToList();
        if (list.Count == 0)
            return 0;

        return list.Average(review => review.Rating);
    }

    public static List<Review> FilterReviews(
        IEnumerable<Review> reviews, string category, string rating)
    {
        IEnumerable<Review> result = reviews;

        if (category != "Все категории")
            result = result.Where(r => r.Category == category);

        if (rating == "1–2 (критические)")
            result = result.Where(r => r.Rating <= 2);
        else if (rating != "Любая оценка")
        {
            if (int.TryParse(rating, out int number))
                result = result.Where(r => r.Rating == number);
        }

        return result.OrderByDescending(r => r.Date).ToList();
    }

    public static string BuildCategoryStatistics(IEnumerable<Review> reviews)
    {
        var groups = reviews.GroupBy(r => r.Category).OrderBy(g => g.Key);
        if (!groups.Any())
            return "Пока нет отзывов.";

        return string.Join(Environment.NewLine,
            groups.Select(g => $"{g.Key}: {CalculateAverage(g):F2} ({g.Count()} отзывов)"));
    }
}
