var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.BookAPI>("bookapi");
builder.AddProject<Projects.Users_API>("usersapi");

builder.Build().Run();
