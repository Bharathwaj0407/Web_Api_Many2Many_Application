using Api_CF_Many2manySln.Application;
using Api_CF_Many2manySln.Data;
using Api_CF_Many2manySln.Infrastucture;
using Api_CF_Many2ManySln.Domain;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<UserPostContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DbConnection")));
builder.Services.AddControllers().AddJsonOptions(o => o.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);


builder.Services.AddScoped < IUserPosts<User, int>, UserRepository>();
builder.Services.AddScoped<UserService>();


builder.Services.AddScoped<IUserPosts<Post, int>, PostRepository>();
builder.Services.AddScoped<PostService>();

builder.Services.AddScoped<IUserPosts<UserPost, int>, UserPostRepository>();
builder.Services.AddScoped<UserPostService>();

builder.Services.AddScoped<IUser<UserPost,string>, UserPostRepository>();
builder.Services.AddScoped<UserPostService>();




var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
