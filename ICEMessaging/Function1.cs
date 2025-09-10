using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations.Schema;

namespace ICEMessaging;

public class Function1
{
    private readonly ILogger<Function1> _logger;
    private readonly object outputTable;

    public Function1(ILogger<Function1> logger)
    {
        _logger = logger;
    }

    [Function("Input")]
    public async Task<IActionResult> Input(
    [HttpTrigger(AuthorizationLevel.Function, "post", Route = null)] HttpRequest req,
    [Table("ChatMessages", Connection = "AzureStorage")],
    ILogger log)
    {
        string name = req.Query["name"];
        string message = req.Query["message"];

        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(message))
        {
            return new BadRequestObjectResult("Please provide both name and message.");
        }

        var chatMessage = new ChatMessage
        {
            Name = name,
            Message = message
        };

        await outputTable.AddAsync(chatMessage);

        return new OkObjectResult($"Stored: {name}: {message}");
    }


    [Function("View")]
    public async Task<IActionResult> View(
    [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req,
    [Table("ChatMessages", Connection = "AzureWebJobsStorage")] TableClient tableClient,
    ILogger log)
    {
        var messages = new List<ChatMessage>();

        await foreach (var entity in tableClient.QueryAsync<ChatMessage>())
        {
            messages.Add(entity);
        }

        return new OkObjectResult(messages); // JSON
    }
}