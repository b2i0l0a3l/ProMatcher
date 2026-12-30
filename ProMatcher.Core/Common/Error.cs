
namespace ProMatcher.Core.Common
{
    public enum ErrorType { NotFound, Validation, Unauthorized, Failure}

    public record Error(string Id, ErrorType Type, string Description);

    public static class Errors
    {
        public static Error NotFound(string entity, object id) =>
            new($"{entity}.NotFound", ErrorType.NotFound, $"{entity} with id '{id}' was not found.");

        public static Error NotFound(string entity, string field, object value) =>
            new($"{entity}.NotFound", ErrorType.NotFound, $"{entity} with {field} '{value}' was not found.");

        public static Error Failure(string entity, string operation) =>
            new($"{entity}.{operation}.Failure", ErrorType.Failure, $"An error occurred while executing {operation} on {entity}.");
    }

}
