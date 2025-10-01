using DL_ApprSystem.Model;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSession();
builder.Services.AddCors(o => o.AddPolicy("MyPolicy", b => {
    b.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader(); //including localhost

    //b.WithOrigins("https://abc.com","https://xyz.com","http://Def.com");
}));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthorization();
app.UseCors("MyPolicy");

app.MapStaticAssets();

//builder.Services.AddDbContext<ContextApprSystem>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=User}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
