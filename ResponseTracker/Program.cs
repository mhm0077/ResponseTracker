using Microsoft.EntityFrameworkCore;
using ResponseTracker.Data;
using ResponseTracker.Hubs;
using ResponseTracker.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages().AddRazorRuntimeCompilation();

builder.Services.AddDbContext<SurveyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ISurveyService, SurveyService>();
builder.Services.AddScoped<IResponseService, ResponseService>();
builder.Services.AddScoped<IInvitationService, InvitationService>();
builder.Services.AddScoped<ISmsService, PishgamRayanSmsService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSignalR();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Survey API", Version = "v1", Description = "سیستم نظرسنجی" });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Survey API v1");
    c.RoutePrefix = "swagger";
});

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SurveyDbContext>();
    try
    {
        db.Database.Migrate();
    }
    catch (Exception ex) when (ex.Message.Contains("already exists"))
    {
        // فایل MDF از قبل وجود دارد — attach می‌شود
    }
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapHub<SurveyHub>("/hubs/survey");
app.MapRazorPages();
app.MapControllers();

app.MapGet("/", () => Results.Redirect("/Admin/Dashboard"));

app.Run();
