using DQM.Api.Business.Context;
using DQM.Api.Business.Repository;

string ApiCorsPolicyName = "_apiCorsPolicy";

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddCors(o => o.AddPolicy(ApiCorsPolicyName, builder => { 
    var corsWhitelist = "*";
    if (corsWhitelist?.Length > 0)
    {
        builder.WithOrigins(corsWhitelist)
            .AllowAnyMethod()
            .AllowAnyHeader()
            .SetIsOriginAllowedToAllowWildcardSubdomains()
            .SetPreflightMaxAge(TimeSpan.FromSeconds(86400));
    }
    else
    {
        builder.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    }

}
            ));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IMaxStatContext, MaxStatContext>();
builder.Services.AddSingleton<IMaxStatRepository, MaxStatRepository>();
builder.Services.AddSingleton<MonsterDataStore, MonsterDataStore>();
builder.Services.AddSingleton<DWM2DataStore>();
builder.Services.AddSingleton<IDWM2Repository, DWM2Repository>();
builder.Services.AddSingleton<IDWM2Context, DWM2Context>();
builder.Services.AddSingleton<ITeamPlannerService, TeamPlannerService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseCors(ApiCorsPolicyName);

app.UseRouting();

app.MapControllers();

app.Run();
