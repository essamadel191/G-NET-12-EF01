using G_NET_12_EF01.Context;

// Database Created
Console.WriteLine("Database start creating !....");
using AppDbContext db = new AppDbContext();
db.Database.EnsureCreated();
Console.WriteLine("Database Created Successfully!");
