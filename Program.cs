using Microsoft.EntityFrameworkCore;
using HunLottery.Models;
using HunLottery.Services;
using Npgsql;

// Helper method to parse CSV line handling quoted values
static string[] ParseCsvLine(string line)
{
    var result = new List<string>();
    var current = "";
    var inQuotes = false;
    
    for (int i = 0; i < line.Length; i++)
    {
        var c = line[i];
        
        if (c == '"')
        {
            inQuotes = !inQuotes;
        }
        else if (c == ',' && !inQuotes)
        {
            result.Add(current.Trim());
            current = "";
        }
        else
        {
            current += c;
        }
    }
    
    result.Add(current.Trim());
    return result.ToArray();
}

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<CoveringNumberService>();

// Add Entity Framework
builder.Services.AddDbContext<LotteryContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Optional database initialization - only run if INIT_DB environment variable is set
var shouldInitializeDb = Environment.GetEnvironmentVariable("INIT_DB")?.ToLower() == "true" || 
                        builder.Configuration.GetValue<bool>("InitializeDatabase", false);

if (shouldInitializeDb)
{
    Console.WriteLine("Database initialization requested...");
    
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<LotteryContext>();
        
        try
        {
            // Run the exact SQL script provided by user
            var sql = @"
                -- Drop & create
                DROP TABLE IF EXISTS public.lotto_649;

                CREATE TABLE public.lotto_649 (
                  product           smallint  NOT NULL,
                  draw_number       integer   NOT NULL PRIMARY KEY,
                  sequence_number   integer   NOT NULL,
                  draw_date         date      NOT NULL,
                  number_drawn_1    smallint  NOT NULL,
                  number_drawn_2    smallint  NOT NULL,
                  number_drawn_3    smallint  NOT NULL,
                  number_drawn_4    smallint  NOT NULL,
                  number_drawn_5    smallint  NOT NULL,
                  number_drawn_6    smallint  NOT NULL,
                  bonus_number      smallint  NOT NULL,
                  -- Optional sanity checks (safe to keep)
                  CONSTRAINT lotto_649_product_chk CHECK (product = 649),
                  CONSTRAINT lotto_649_nums_range_chk CHECK (
                    number_drawn_1 BETWEEN 1 AND 49 AND
                    number_drawn_2 BETWEEN 1 AND 49 AND
                    number_drawn_3 BETWEEN 1 AND 49 AND
                    number_drawn_4 BETWEEN 1 AND 49 AND
                    number_drawn_5 BETWEEN 1 AND 49 AND
                    number_drawn_6 BETWEEN 1 AND 49 AND
                    bonus_number   BETWEEN 1 AND 49
                  )
                );

                -- draw_date appears unique in your file; index it (or make it UNIQUE)
                CREATE UNIQUE INDEX IF NOT EXISTS idx_lotto_649_draw_date
                  ON public.lotto_649 (draw_date);
            ";
            
            await context.Database.ExecuteSqlRawAsync(sql);
            Console.WriteLine("lotto_649 table created successfully!");
            
            // Create winning_numbers table
            var winningNumbersSql = @"
                DROP TABLE IF EXISTS public.winning_numbers;
                CREATE TABLE public.winning_numbers (
                    sequence_number INTEGER NOT NULL,
                    draw_date DATE NOT NULL,
                    winning_number TEXT NOT NULL,
                    matching_numbers INTEGER NOT NULL,
                    numbers_matched INTEGER NOT NULL,
                    PRIMARY KEY (sequence_number, draw_date, winning_number)
                );
                
                CREATE INDEX IF NOT EXISTS idx_winning_numbers_sequence_number ON public.winning_numbers(sequence_number);
                CREATE INDEX IF NOT EXISTS idx_winning_numbers_draw_date ON public.winning_numbers(draw_date);
            ";
            
            await context.Database.ExecuteSqlRawAsync(winningNumbersSql);
            Console.WriteLine("winning_numbers table created successfully!");
            
            // Create covering_numbers temp table
            var coveringNumbersSql = @"
                DROP TABLE IF EXISTS public.covering_numbers;
                CREATE TABLE public.covering_numbers (
                    sequence_number INTEGER NOT NULL,
                    covering_combo TEXT NOT NULL,
                    PRIMARY KEY (sequence_number, covering_combo)
                );
                
                CREATE INDEX IF NOT EXISTS idx_covering_numbers_sequence ON public.covering_numbers(sequence_number);
            ";
            
            await context.Database.ExecuteSqlRawAsync(coveringNumbersSql);
            Console.WriteLine("covering_numbers table created successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Table creation failed: {ex.Message}");
            throw; // Re-throw to stop application if table creation fails
        }
        
        // Populate the table with data from CSV
        var csvPath = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "649.csv");
        
        if (File.Exists(csvPath))
        {
            try
            {
                var lines = await File.ReadAllLinesAsync(csvPath);
                var headerSkipped = false;
                var recordsInserted = 0;
                
                foreach (var line in lines)
                {
                    if (!headerSkipped)
                    {
                        headerSkipped = true;
                        continue; // Skip header row
                    }
                    
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    
                    // Parse CSV line properly handling quoted values
                    var values = ParseCsvLine(line);
                    if (values.Length >= 11)
                    {
                        var insertSql = @"
                            INSERT INTO public.lotto_649 (
                                product, draw_number, sequence_number, draw_date,
                                number_drawn_1, number_drawn_2, number_drawn_3, 
                                number_drawn_4, number_drawn_5, number_drawn_6, bonus_number
                            ) VALUES (
                                @product, @draw_number, @sequence_number, @draw_date,
                                @number_drawn_1, @number_drawn_2, @number_drawn_3,
                                @number_drawn_4, @number_drawn_5, @number_drawn_6, @bonus_number
                            ) ON CONFLICT (draw_number) DO NOTHING";
                        
                        await context.Database.ExecuteSqlRawAsync(insertSql,
                            new Npgsql.NpgsqlParameter("@product", int.Parse(values[0])),
                            new Npgsql.NpgsqlParameter("@draw_number", int.Parse(values[1])),
                            new Npgsql.NpgsqlParameter("@sequence_number", int.Parse(values[2])),
                            new Npgsql.NpgsqlParameter("@draw_date", DateTime.Parse(values[3])),
                            new Npgsql.NpgsqlParameter("@number_drawn_1", int.Parse(values[4])),
                            new Npgsql.NpgsqlParameter("@number_drawn_2", int.Parse(values[5])),
                            new Npgsql.NpgsqlParameter("@number_drawn_3", int.Parse(values[6])),
                            new Npgsql.NpgsqlParameter("@number_drawn_4", int.Parse(values[7])),
                            new Npgsql.NpgsqlParameter("@number_drawn_5", int.Parse(values[8])),
                            new Npgsql.NpgsqlParameter("@number_drawn_6", int.Parse(values[9])),
                            new Npgsql.NpgsqlParameter("@bonus_number", int.Parse(values[10]))
                        );
                        recordsInserted++;
                    }
                }
                
                Console.WriteLine($"lotto_649 table populated successfully! {recordsInserted} records inserted.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error populating table: {ex.Message}");
                throw; // Re-throw to stop application if data loading fails
            }
        }
        else
        {
            Console.WriteLine($"CSV file not found at: {csvPath}");
            Console.WriteLine("Skipping data population...");
        }
    }
    
    Console.WriteLine("Database initialization completed!");
}
else
{
    Console.WriteLine("Skipping database initialization. Set INIT_DB=true environment variable or InitializeDatabase=true in appsettings to initialize database.");
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Configure static files with explicit options
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        // Add cache busting headers
        ctx.Context.Response.Headers.Append("Cache-Control", "no-cache, no-store, must-revalidate");
        ctx.Context.Response.Headers.Append("Pragma", "no-cache");
        ctx.Context.Response.Headers.Append("Expires", "0");
    }
});

app.UseRouting();

app.UseAuthorization();

// Add a test endpoint to verify CSS is accessible
app.MapGet("/test-css", () => "CSS test endpoint working!");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Lottery}/{action=Index}/{id?}");

// Configure Kestrel to use a specific port
app.Urls.Add("http://0.0.0.0:15000");

Console.WriteLine("Starting HunLottery application...");
Console.WriteLine("Application will be available at: http://localhost:15000");

app.Run();
