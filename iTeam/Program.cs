using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession();

// ✅ Setup JWT Bearer Auth (with token from cookie)
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = "iTeamAPI", 
        ValidAudience = "iTeamUsers", 
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("0b8168f055f9d80ae25a145527391145adec5e7ff98b68eef643076a4e93598fc444a57f9d32f05f786536ccb5847b54b83fd23c54489ebc9ab057887991b76bc8f92293b1446759d42a42be26fd5b3a4ed8f03c0b72e91a59274258bdd7f7d457a20fff91b447c485ff9d8b800e6b178b616bf18991797cf3a0e8c9e2ad354c2fef33ebd9b9378c627038dc21cb59bdf8f0f4323d2b27bd08b12dcc747759cb3539dee6dcf85955f27b61567e5a7b95f6419ac5e6b3062cb8ba11ebfc9867c8a650d1a0469e3a28979486c7287310925b6c90a770423696c0ff6c40bdd677f89096f5a0e472af85580b4554850dca6330912891d409d2443f9697ec70745bb8")) // <- same secret key as in API
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var token = context.HttpContext.Request.Cookies["JWTToken"];
            if (!string.IsNullOrEmpty(token))
            {
                context.Token = token;
            }
            return Task.CompletedTask;
        }
    };
});

var app = builder.Build();

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();
app.UseAuthentication(); 
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}");

app.Run();
