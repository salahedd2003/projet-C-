using NeedfulThings.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace NeedfulThings.Infrastructure;

public static class SeedData
{
    public static void Initialize(NeedfulThingsContext context)
    {
        if (context == null) throw new ArgumentNullException(nameof(context));

        // Ensure database created (works for InMemory and relational providers)
        context.Database.Migrate();

        SeedCatalogue(context);

        if (context.Regions.Any())
        {
            return; // DB has been seeded
        }

        var regions = new List<Region>
        {
            new Region {Name = "Nord"},
            new Region {Name = "Sud"},
            new Region {Name = "Est"},
            new Region {Name = "Ouest"}
        };

        context.Regions.AddRange(regions);
        context.SaveChanges();

        var forecasts = new List<WeatherForecast>();
        var rng = new Random(42);
        foreach (var region in regions)
        {
            for (int i = 1; i <= 3; i++)
            {
                forecasts.Add(new WeatherForecast
                {
                    Date = DateOnly.FromDateTime(DateTime.Now.AddDays(i)),
                    TemperatureC = rng.Next(-10, 35),
                    Summary = Summaries[Random.Shared.Next(Summaries.Length)],
                    RegionId = region.Id
                });
            }
        }

        context.WeatherForecasts.AddRange(forecasts);
        context.SaveChanges();
    }

    private static void SeedCatalogue(NeedfulThingsContext context)
    {
        if (context.Subjects.Any())
            return;

        var subjects = new Dictionary<int, Subject>();
        foreach (var line in ReadCsv("subjects.csv"))
        {
            var columns = line.Split(',');
            int csvId = int.Parse(columns[0]);
            subjects[csvId] = new Subject { Name = columns[1] };
        }

        var authors = new Dictionary<int, Author>();
        foreach (var line in ReadCsv("authors.csv"))
        {
            var columns = line.Split(',');
            int csvId = int.Parse(columns[0]);
            authors[csvId] = new Author
            {
                LastName = columns[1],
                FirstName = columns[2],
                BirthDate = DateOnly.Parse(columns[3], CultureInfo.InvariantCulture)
            };
        }

        var books = new List<Book>();
        foreach (var line in ReadCsv("books.csv"))
        {
            var columns = line.Split(',');
            books.Add(new Book
            {
                Author = authors[int.Parse(columns[1])],
                Subject = subjects[int.Parse(columns[2])],
                Title = columns[3],
                Isbn = columns[4],
                PageCount = int.Parse(columns[5]),
                StockQuantity = int.Parse(columns[6]),
                Price = decimal.Parse(columns[7], CultureInfo.InvariantCulture),
                PublishYear = int.Parse(columns[8])
            });
        }

        context.Subjects.AddRange(subjects.Values);
        context.Authors.AddRange(authors.Values);
        context.Books.AddRange(books);
        context.SaveChanges();
    }

    private static IEnumerable<string> ReadCsv(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", fileName);
        return File.ReadAllLines(path).Skip(1);
    }

    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];
}
