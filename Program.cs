using Microsoft.Bot.Builder;
using Microsoft.Bot.Builder.Integration.AspNet.Core;
using Microsoft.Bot.Connector.Authentication;
using MiniAlertBot.Bots;
using MiniAlertBot.Services;
using Asplenz.EmailService;

var builder = WebApplication.CreateBuilder(args);
// En local : http://localhost:5000. Teams nécessite une URL HTTPS publique.
builder.WebHost.UseUrls("http://localhost:5000");
builder.Services.AddControllers();

// Stockages partagés pendant la durée de vie de l'application.
builder.Services.AddSingleton<RecipientStore>();
builder.Services.AddSingleton<ConversationStore>();

// Microsoft Bot Framework : réception des événements Teams.
builder.Services.AddSingleton<BotFrameworkAuthentication, ConfigurationBotFrameworkAuthentication>();
builder.Services.AddSingleton<AdapterWithErrorHandler>();
// Même instance exposée sous deux types :
// IBotFrameworkHttpAdapter pour MessagesController, BotAdapter pour l'envoi proactif.
builder.Services.AddSingleton<IBotFrameworkHttpAdapter>(sp => sp.GetRequiredService<AdapterWithErrorHandler>());
builder.Services.AddSingleton<BotAdapter>(sp => sp.GetRequiredService<AdapterWithErrorHandler>());
builder.Services.AddTransient<IBot, TeamsBot>();

// Choisir UNE implémentation de INotificationService à la fois.
// Ancien exercice :
// builder.Services.AddTransient<INotificationService, IncidentDeskServiceAdapter>();
// builder.Services.AddTransient<INotificationService, ConsoleNotificationService>();
// builder.Services.AddTransient<INotificationService, FileNotificationService>();
//builder.Services.AddTransient<INotificationService, TeamsNotificationService>();
builder.Services.AddSingleton<
    INotificationService,
    ConsoleNotificationService>();

//builder.Services.AddHttpClient<
//    INotificationService,
//    LogNotificationService>(client =>
//{
//    client.BaseAddress = new Uri("http://localhost:5055/");
//});
builder.Services.AddSingleton<EmailService>();
builder.Services.AddSingleton<INotificationService, EmailNotificationAdapter>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
app.MapControllers();
app.MapGet("/", () => Results.Ok(new { application = "Mini Alert Bot", status = "running" }));
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.Run();
