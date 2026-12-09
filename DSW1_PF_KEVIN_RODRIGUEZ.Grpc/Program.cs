using DSW1_PF_KEVIN_RODRIGUEZ.Grpc.Repositories;
using DSW1_PF_KEVIN_RODRIGUEZ.Grpc.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();
builder.Services.AddScoped<IReportRepository, ReportRepository>();

var app = builder.Build();

app.MapGrpcService<ReportQueryService>();

app.Run();
