using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var pgUser = builder.AddParameter("pg-user");
var pgPassword = builder.AddParameter("pg-password", secret: true);

var postgres = builder.AddPostgres("postgres", pgUser, pgPassword)
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDataVolume("chesssourcing-postgres-volume")
    .WithPgAdmin();

var db = postgres.AddDatabase("chesssourcing-db");

builder.AddProject<ChessSourcing_Api>("chesssourcing-api")
    .WaitFor(db)
    .WithReference(db);

builder.Build().Run();
