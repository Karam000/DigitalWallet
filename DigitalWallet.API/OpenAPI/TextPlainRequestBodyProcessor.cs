using NJsonSchema;
using NSwag;
using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Contexts;

namespace DigitalWallet.API.OpenApi
{
    public class TextPlainRequestBodyProcessor : IOperationProcessor
    {
        public bool Process(OperationProcessorContext context)
        {
            var body = context.OperationDescription.Operation.RequestBody;
            if (body is null)
                return true;

            body.Content.Clear();
            body.Content["text/plain"] = new OpenApiMediaType
            {
                Schema = new JsonSchema { Type = JsonObjectType.String }
            };

            return true;
        }
    }
}