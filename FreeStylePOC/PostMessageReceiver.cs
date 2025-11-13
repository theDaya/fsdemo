using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.JSInterop;

namespace FreeStyler // <- match your project namespace
{
    public static class PostMessageReceiver
    {
        [JSInvokable]
        public static Task OnPostMessageStatic(JsonElement message)
        {
            var json = JsonSerializer.Serialize(message);
            Console.WriteLine($"[OnPostMessageStatic] {json}");

            // If you want to hook this into something (state/store/event), you can later.
            return Task.CompletedTask;
        }
    }
}
