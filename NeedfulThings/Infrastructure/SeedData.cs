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
        SeedClients(context);
        SeedSellers(context);
        SeedCaddies(context);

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
        if (context.Authors.Any())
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

    private static void SeedClients(NeedfulThingsContext context)
    {

        if (context.Clients.Any())
            return;

        var clients = new List<Client>();
        foreach (var line in ReadCsv("clients.csv"))
        { 
            var columns = line.Split(",");
            string? nGSM;
            if (columns[8] == "")
                 nGSM = null;
            else
                nGSM = columns[8];


            clients.Add(new Client {
                LastName = columns[1],
                FirstName = columns[2],
                Email = columns[3],
                Address = columns[4],
                PostalCode = columns[5],
                City = columns[6],
                Country = columns[7],
                Phone = nGSM
             
                });
        }

        context.Clients.AddRange(clients);
        context.SaveChanges();
    }

    private static void SeedSellers(NeedfulThingsContext context)
    {
        if (context.Sellers.Any())
            return;


        var sellers = new Dictionary<int, Seller>();
        foreach (var line in ReadCsv("sellers.csv"))
        {

            var columns = line.Split(",");
            var csvId = int.Parse(columns[0]);
            sellers[csvId] = new Seller { Name = columns[1], Tva = columns[2] };

        }

        var books = context.Books.ToDictionary(b => b.Isbn);

        var sellerItems = new List<SellerItem>();
        foreach (var line in ReadCsv("seller_items.csv"))
        {
            var columns = line.Split(',');
            sellerItems.Add(new SellerItem
            {
                Seller = sellers[int.Parse(columns[0])],
                Book = books[columns[1]],
                QuantityInStock = int.Parse(columns[2]),
                Price = decimal.Parse(columns[3], CultureInfo.InvariantCulture)
            });


        }           
            context.Sellers.AddRange(sellers.Values);
            context.SellerItems.AddRange(sellerItems);
            context.SaveChanges();

    }

    private static void SeedCaddies (NeedfulThingsContext context) 
    {

        if (context.Caddies.Any())
            return;

        var clients = context.Clients.ToDictionary(c => c.Email);
        var books = context.Books.ToDictionary (b => b.Isbn);

        var caddies = new Dictionary<int, Caddy> ();
        foreach(var line in ReadCsv("caddies.csv"))
        {
            var columns = line.Split(",");
            var CsvId = int.Parse(columns[0]);
            caddies[CsvId] = new Caddy
            {

                Client = clients[columns[1]],
                Date = DateTime.Parse(columns[2], CultureInfo.InvariantCulture),
                Payed = bool.Parse(columns[3]),
                Amount = 0

            };
        }

        var caddyitems = new List<CaddyItem>();
        foreach( var line in ReadCsv("caddy_items.csv")) 
        {

            var columns = line.Split(",");
            var caddy = caddies[int.Parse(columns[0])];
            var book = books[columns[1]];
            var quantity = int.Parse(columns[2]);

            caddyitems.Add(new CaddyItem {
                Quantity = quantity,
                Caddy = caddy,
                Book = book
            });
            caddy.Amount += quantity * book.Price;
        
        }
        context.Caddies.AddRange(caddies.Values);
        context.CaddyItems.AddRange(caddyitems);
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
