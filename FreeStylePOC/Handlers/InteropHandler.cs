using System.Text.Json;
using Microsoft.JSInterop;

namespace FreeStyler.Handlers
{
    public class InteropHandler
    {
        [JSInvokable("ReceiveHostMessage")]
        public static void ReceiveHostMessage(JsonElement data)
        {
            Console.WriteLine("Payload from host app: " + data.ToString());
            // You can now deserialize and store this in a service, or trigger an event
        }
    }
}
