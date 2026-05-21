var builder = DistributedApplication.CreateBuilder(args);

var mongoUser = builder.AddParameter("mongo-username", "admin");
var mongoPassword = builder.AddParameter("mongo-password", "monipipe-dev-password", secret: true);

var mongo = builder.AddMongoDB("mongo", userName: mongoUser, password: mongoPassword)
    .WithMongoExpress(express => express.WithHostPort(8081))
    .WithDataVolume("monipipe-mongo-data-v3");

var monipipeDb = mongo.AddDatabase("monipipe");

var keycloakRealmImport = Path.Combine(builder.AppHostDirectory, "..", "..", "..", "infra", "keycloak");

var keycloak = builder.AddKeycloak("keycloak", port: 8080)
    .WithEndpoint("https", e =>
    {
        e.Port = 8443;
        e.TargetPort = 8443;
    })
    .WithDataVolume("monipipe-keycloak-data")
    .WithRealmImport(keycloakRealmImport)
    .WithEnvironment("KC_BOOTSTRAP_ADMIN_USERNAME", "admin")
    .WithEnvironment("KC_BOOTSTRAP_ADMIN_PASSWORD", "admin");

var api = builder.AddProject<Projects.MoniPipe_Api>("api")
    .WithReference(monipipeDb)
    .WaitFor(mongo)
    .WaitFor(keycloak)
    .WithEnvironment("Mongo__ConnectionString", mongo.Resource.ConnectionStringExpression)
    .WithEnvironment("Mongo__DatabaseName", "monipipe")
    .WithEnvironment("Keycloak__Authority", "https://localhost:8443/realms/monipipe")
    .WithEnvironment("Keycloak__Audience", "monipipe-api")
    .WithEnvironment("Keycloak__RequireHttpsMetadata", "true")
    .WithEnvironment("Cors__AllowedOrigin", "http://localhost:5173");

builder.AddBunApp("dashboard", "../../monipipe-dashboard", "dev")
    .WithBunPackageInstallation()
    .WithReference(api)
    .WaitFor(api)
    .WithHttpEndpoint(port: 5173, targetPort: 5173, env: "PORT", isProxied: false)
    .WithExternalHttpEndpoints();

builder.Build().Run();
