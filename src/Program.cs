using System.Text.Json;
using PengVIn.Runtime;

var gpu = "RTX-4070-Super";
var vramGb = 12;
var api = "vulkan";

for (var i = 0; i < args.Length; i++)
{
    if (args[i] == "--gpu" && i + 1 < args.Length)
    {
        gpu = args[++i];
    }
    else if (args[i] == "--vram-gb" && i + 1 < args.Length && int.TryParse(args[++i], out var parsed))
    {
        vramGb = parsed;
    }
    else if (args[i] == "--api" && i + 1 < args.Length)
    {
        api = args[++i];
    }
}

var budget = HardwareBudget.Compute(gpu, vramGb, api);
var cachePlan = CachePlan.ForSystem(budget.GraphicsApi, Environment.ProcessorCount);

var payload = new
{
    runtime = "PengVIn",
    release = "v0.3.1",
    budget,
    cachePlan
};

Console.WriteLine(JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true }));
