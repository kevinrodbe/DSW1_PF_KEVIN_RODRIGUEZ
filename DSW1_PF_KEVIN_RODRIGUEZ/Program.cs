using System.Globalization;
using System.Text.Json.Serialization;
using DSW1_PF_KEVIN_RODRIGUEZ.Hubs;
using DSW1_PF_KEVIN_RODRIGUEZ.Protos;
using DSW1_PF_KEVIN_RODRIGUEZ.Repositories;
using DSW1_PF_KEVIN_RODRIGUEZ.Services;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddGrpcClient<ReportQuery.ReportQueryClient>(options =>
    options.Address = new Uri(builder.Configuration["GrpcSettings:ReportUrl"]!));

builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IStallRepository, StallRepository>();
builder.Services.AddScoped<IConceptRepository, ConceptRepository>();
builder.Services.AddScoped<IDebtRepository, DebtRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IStallService, StallService>();
builder.Services.AddScoped<IConceptService, ConceptService>();
builder.Services.AddScoped<IDebtService, DebtService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IReportService, ReportService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapHub<NotificationsHub>("/notifications");
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
