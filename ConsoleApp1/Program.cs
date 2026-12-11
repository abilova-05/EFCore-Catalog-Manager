using ConsoleApp1.Domain.Models;
using Repository.Data;
using Service.Services;
using Repository.Repositories;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

AppDbContext context = new AppDbContext();
context.Database.EnsureCreated();

LaptopRepository laptopRepo = new LaptopRepository(context);
DirectorRepository directorRepo = new DirectorRepository(context);
MovieRepository movieRepo = new MovieRepository(context);
ReviewRepository reviewRepo = new ReviewRepository(context);

LaptopService laptopService = new LaptopService(laptopRepo);
DirectorService directorService = new DirectorService(directorRepo);
MovieService movieService = new MovieService(movieRepo, directorRepo);
ReviewService reviewService = new ReviewService(reviewRepo, movieRepo);

SeedData(laptopService, directorService, movieService, reviewService);

while (true)
{
    Console.WriteLine("\n=== ƏSAS MENYU ===");
    Console.WriteLine("1. Laptop (Noutbuklar)");
    Console.WriteLine("2. Director (Rejissorlar)");
    Console.WriteLine("3. Movie (Filmlər)");
    Console.WriteLine("4. Review (Rəylər)");
    Console.WriteLine("0. Çıxış");
    Console.Write("Seçiminiz: ");
    string mainChoice = Console.ReadLine() ?? "";

    if (mainChoice == "0") break;

    try
    {
        switch (mainChoice)
        {
            case "1": LaptopMenu(laptopService); break;
            case "2": DirectorMenu(directorService); break;
            case "3": MovieMenu(movieService, directorService); break;
            case "4": ReviewMenu(reviewService, movieService); break;
            default: Console.WriteLine("Yanlış seçim!"); break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"XƏTA: {ex.Message}");
    }
}

static void LaptopMenu(LaptopService service)
{
    Console.WriteLine("\n--- LAPTOP MENYUSU ---");
    Console.WriteLine("1. Hamısını göstər | 2. ID ilə tap | 3. Yeni əlavə et | 4. Yenilə | 5. Sil");
    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            foreach (var l in service.GetAll())
                Console.WriteLine($"ID: {l.id} | Model: {l.Name} | RAM: {l.RamGB} GB");
            break;
        case "2":
            Console.Write("ID daxil edin: ");
            var item = service.GetById(int.Parse(Console.ReadLine()!));
            Console.WriteLine($"ID: {item.id} | Model: {item.Name} | RAM: {item.RamGB} GB");
            break;
        case "3":
            Console.Write("Model adı: ");
            string name = Console.ReadLine()!;
            Console.Write("RAM (GB): ");
            int ram = int.Parse(Console.ReadLine()!);
            service.Create(new Laptop { Name = name, RamGB = ram });
            Console.WriteLine("Noutbuk əlavə edildi!");
            break;
        case "4":
            Console.Write("Yenilənəcək ID: ");
            int upId = int.Parse(Console.ReadLine()!);
            Console.Write("Yeni ad: ");
            string newName = Console.ReadLine()!;
            Console.Write("Yeni RAM: ");
            int newRam = int.Parse(Console.ReadLine()!);
            service.Update(new Laptop { id = upId, Name = newName, RamGB = newRam });
            Console.WriteLine("Noutbuk yeniləndi!");
            break;
        case "5":
            Console.Write("Silinəcək ID: ");
            service.Delete(int.Parse(Console.ReadLine()!));
            Console.WriteLine("Noutbuk silindi!");
            break;
    }
}

static void DirectorMenu(DirectorService service)
{
    Console.WriteLine("\n--- DIRECTOR MENYUSU ---");
    Console.WriteLine("1. Hamısını göstər | 2. ID ilə tap | 3. Yeni əlavə et | 4. Yenilə | 5. Sil");
    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            foreach (var d in service.GetAll())
                Console.WriteLine($"ID: {d.id} | Ad Soyad: {d.FullName} | Yaş: {d.Age}");
            break;
        case "2":
            Console.Write("ID daxil edin: ");
            var item = service.GetById(int.Parse(Console.ReadLine()!));
            Console.WriteLine($"ID: {item.id} | Ad Soyad: {item.FullName} | Yaş: {item.Age}");
            break;
        case "3":
            Console.Write("Ad Soyad: ");
            string name = Console.ReadLine()!;
            Console.Write("Yaş: ");
            int age = int.Parse(Console.ReadLine()!);
            service.Create(new Director { FullName = name, Age = age });
            Console.WriteLine("Rejissor əlavə edildi!");
            break;
        case "4":
            Console.Write("Yenilənəcək ID: ");
            int upId = int.Parse(Console.ReadLine()!);
            Console.Write("Yeni Ad Soyad: ");
            string newName = Console.ReadLine()!;
            Console.Write("Yeni Yaş: ");
            int newAge = int.Parse(Console.ReadLine()!);
            service.Update(new Director { id = upId, FullName = newName, Age = newAge });
            Console.WriteLine("Rejissor yeniləndi!");
            break;
        case "5":
            Console.Write("Silinəcək ID: ");
            service.Delete(int.Parse(Console.ReadLine()!));
            Console.WriteLine("Rejissor silindi!");
            break;
    }
}

static void MovieMenu(MovieService movieService, DirectorService directorService)
{
    Console.WriteLine("\n--- MOVIE MENYUSU ---");
    Console.WriteLine("1. Hamısını göstər | 2. ID ilə tap | 3. Yeni əlavə et | 4. Yenilə | 5. Sil");
    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            foreach (var m in movieService.GetAll())
                Console.WriteLine($"ID: {m.id} | Film: {m.Name} | Janr: {m.Genre} | İl: {m.ReleaseYear} | Rejissor: {m.Director?.FullName}");
            break;
        case "2":
            Console.Write("ID daxil edin: ");
            var item = movieService.GetById(int.Parse(Console.ReadLine()!));
            Console.WriteLine($"ID: {item.id} | Film: {item.Name} | Janr: {item.Genre} | İl: {item.ReleaseYear} | Rejissor: {item.Director?.FullName}");
            break;
        case "3":
            Console.Write("Film adı: ");
            string name = Console.ReadLine()!;
            Console.Write("Janr: ");
            string genre = Console.ReadLine()!;
            Console.Write("Buraxılış ili: ");
            int year = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Mövcud Rejissorlar:");
            foreach (var d in directorService.GetAll()) Console.WriteLine($"  {d.id} - {d.FullName}");
            Console.Write("Rejissor ID: ");
            int dirId = int.Parse(Console.ReadLine()!);
            movieService.Create(new Movie { Name = name, Genre = genre, ReleaseYear = year, DirectorId = dirId });
            Console.WriteLine("Film əlavə edildi!");
            break;
        case "4":
            Console.Write("Yenilənəcək Film ID: ");
            int upId = int.Parse(Console.ReadLine()!);
            Console.Write("Yeni ad: ");
            string newName = Console.ReadLine()!;
            Console.Write("Yeni janr: ");
            string newGenre = Console.ReadLine()!;
            Console.Write("Yeni il: ");
            int newYear = int.Parse(Console.ReadLine()!);
            Console.Write("Yeni Rejissor ID: ");
            int newDirId = int.Parse(Console.ReadLine()!);
            movieService.Update(new Movie { id = upId, Name = newName, Genre = newGenre, ReleaseYear = newYear, DirectorId = newDirId });
            Console.WriteLine("Film yeniləndi!");
            break;
        case "5":
            Console.Write("Silinəcək ID: ");
            movieService.Delete(int.Parse(Console.ReadLine()!));
            Console.WriteLine("Film silindi!");
            break;
    }
}

static void ReviewMenu(ReviewService reviewService, MovieService movieService)
{
    Console.WriteLine("\n--- REVIEW MENYUSU ---");
    Console.WriteLine("1. Hamısını göstər | 2. ID ilə tap | 3. Yeni əlavə et | 4. Yenilə | 5. Sil");
    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            foreach (var r in reviewService.GetAll())
                Console.WriteLine($"ID: {r.id} | Film: {r.Movie?.Name} | Xal: {r.Rating}/10 | Rəy: {r.Comment}");
            break;
        case "2":
            Console.Write("ID daxil edin: ");
            var item = reviewService.GetById(int.Parse(Console.ReadLine()!));
            Console.WriteLine($"ID: {item.id} | Film: {item.Movie?.Name} | Xal: {item.Rating}/10 | Rəy: {item.Comment}");
            break;
        case "3":
            Console.WriteLine("Mövcud Filmlər:");
            foreach (var m in movieService.GetAll()) Console.WriteLine($"  {m.id} - {m.Name}");
            Console.Write("Film ID: ");
            int movieId = int.Parse(Console.ReadLine()!);
            Console.Write("Reytinq (1-10): ");
            int rating = int.Parse(Console.ReadLine()!);
            Console.Write("Rəyiniz: ");
            string comment = Console.ReadLine()!;
            reviewService.Create(new Review { MovieId = movieId, Rating = rating, Comment = comment });
            Console.WriteLine("Rəy əlavə edildi!");
            break;
        case "4":
            Console.Write("Yenilənəcək Rəy ID: ");
            int upId = int.Parse(Console.ReadLine()!);
            Console.Write("Yeni Reytinq (1-10): ");
            int newRating = int.Parse(Console.ReadLine()!);
            Console.Write("Yeni Rəy: ");
            string newComment = Console.ReadLine()!;
            reviewService.Update(new Review { id = upId, Rating = newRating, Comment = newComment });
            Console.WriteLine("Rəy yeniləndi!");
            break;
        case "5":
            Console.Write("Silinəcək ID: ");
            reviewService.Delete(int.Parse(Console.ReadLine()!));
            Console.WriteLine("Rəy silindi!");
            break;
    }
}

static void SeedData(LaptopService laptopService, DirectorService directorService, MovieService movieService, ReviewService reviewService)
{
    if (laptopService.GetAll().Count == 0)
    {
        for (int i = 1; i <= 10; i++)
            laptopService.Create(new Laptop { Name = $"ThinkPad X1 Gen {i}", RamGB = (i % 2 == 0) ? 16 : 32 });
    }

    if (directorService.GetAll().Count == 0)
    {
        string[] directors = { "Christopher Nolan", "Quentin Tarantino", "Martin Scorsese", "Steven Spielberg", "Denis Villeneuve", "David Fincher", "Ridley Scott", "Stanley Kubrick", "James Cameron", "Guy Ritchie" };
        for (int i = 0; i < 10; i++)
            directorService.Create(new Director { FullName = directors[i], Age = 45 + i * 2 });
    }

    if (movieService.GetAll().Count == 0)
    {
        var allDirectors = directorService.GetAll();
        string[] movies = { "Inception", "Pulp Fiction", "Goodfellas", "Jurassic Park", "Dune", "Fight Club", "Gladiator", "The Shining", "Avatar", "Snatch" };
        string[] genres = { "Sci-Fi", "Crime", "Drama", "Adventure", "Sci-Fi", "Thriller", "Action", "Horror", "Sci-Fi", "Comedy" };
        for (int i = 0; i < 10; i++)
            movieService.Create(new Movie { Name = movies[i], Genre = genres[i], ReleaseYear = 1990 + i * 3, DirectorId = allDirectors[i].id });
    }

    if (reviewService.GetAll().Count == 0)
    {
        var allMovies = movieService.GetAll();
        for (int i = 0; i < 10; i++)
            reviewService.Create(new Review { Comment = $"{allMovies[i].Name} möhtəşəm filmdir! (#{i + 1})", Rating = 8 + (i % 3), MovieId = allMovies[i].id });
    }
}