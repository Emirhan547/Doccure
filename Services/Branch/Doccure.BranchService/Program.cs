using Doccure.Shared.Errors;
using Doccure.BranchService.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDoccureApiDefaults();


builder.Services.AddBranchServiceExt(builder.Configuration);
builder.Services.AddControllers();


var app = builder.Build();


app.UseDoccureExceptionHandling();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
