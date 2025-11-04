using Microsoft.AspNetCore.HttpLogging;
using Microsoft.Extensions.FileProviders;

using System.Net;

using VeryGenericSite.Services.AddresServices.CountryCodes;
using VeryGenericSite.Services.AddresServices.CountryCodes.CountryCodeValidation;
using VeryGenericSite.Services.AddresServices.CountryCodes.CountryCodeValidation.Interfaces;
using VeryGenericSite.Services.AddresServices.CountryCodes.Interfaces;
using VeryGenericSite.Services.BookingService.BookingReciever;

var builder = WebApplication.CreateBuilder(args);
//add services to the controller 


builder.Services.AddControllersWithViews();

builder.Services.AddAntiforgery();

builder.Services.AddHttpLogging(x => {
    x.LoggingFields = Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.Duration
    | Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.Request
    | Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.RequestScheme
    | Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.RequestPath;
    x.CombineLogs = true;
    x.RequestBodyLogLimit = 0;
    x.ResponseBodyLogLimit = 0;
});

builder.Services.AddRazorPages()
   .AddRazorRuntimeCompilation();

builder.Services.AddMvcCore()
  .AddRazorRuntimeCompilation();

builder.Services.AddMvc();

//no config for now, this will need to be either transient
//or somehow cached for mulitlanguage support, config would throw out the correcto one
//depeding on lanugage. //Need to make a config for this to work, right now the CodeFactory is being resolved as a dependecy, which it shouldnt.
builder.Services.AddMetrics();
builder.Services.AddLogging();

builder.WebHost.UseKestrel();

var app = builder.Build();
// Add services to the container.
  app.UseForwardedHeaders(new ForwardedHeadersOptions()
  {
      ForwardedHeaders = Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.All,
      KnownProxies = { IPAddress.Parse("::1"), IPAddress.Parse("127.0.0.1") }
  });

if (!app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseExceptionHandler("/Home/Error");
    // Configure the HTTP request pipeline.
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();

}
  //    app.UseStaticFiles(new StaticFileOptions
  //    {
  //        FileProvider = new PhysicalFileProvider(System.IO.Path.Combine(app.Environment.WebRootPath, "Scheduler")),
  //        RequestPath = "Scheduler",
  //        OnPrepareResponse = context =>
  //        {
  //            if (!context.Context.User.Identity.IsAuthenticated)
  //            {
  //                context.Context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
  //            }
  //        }
  //    }) ;
//app.UseHostFiltering();
//app.UseHttpsRedirection();
app.UseCookiePolicy();
app.UseRouting();
app.UseHttpLogging();
app.UseAuthorization();
app.UseAuthentication();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.UseStaticFiles();

app.Run();
