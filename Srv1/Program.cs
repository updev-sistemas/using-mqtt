using Database;
using Srv1;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddDatabase(builder.Configuration);
var host = builder.Build();
host.Run();