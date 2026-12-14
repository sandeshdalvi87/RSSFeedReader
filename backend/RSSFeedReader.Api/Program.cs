using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<SubscriptionService>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5213")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();

app.MapGet("/api/subscriptions", (SubscriptionService subscriptions) =>
    Results.Ok(subscriptions.GetAll()));

app.MapPost("/api/subscriptions", (AddSubscriptionRequest request, SubscriptionService subscriptions) =>
{
    var result = subscriptions.Add(request.Url);

    return result.Status switch
    {
        AddSubscriptionStatus.Added => Results.Created($"/api/subscriptions", new Subscription(result.Url!)),
        AddSubscriptionStatus.Invalid => Results.BadRequest(new { error = "Enter a valid absolute HTTP or HTTPS URL." }),
        AddSubscriptionStatus.Duplicate => Results.Conflict(new { error = "This subscription is already in the list." }),
        _ => Results.BadRequest()
    };
});

app.Run();
