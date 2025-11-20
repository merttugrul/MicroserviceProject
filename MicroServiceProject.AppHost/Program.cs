var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.BookAPI>("bookapi");

builder.Build().Run();
