namespace PokemonScisaDaniel.Models
{
    public class Result<T>
    {
        public T? Data { get; set; }
        public bool Success { get; set; }
        public string? Message { get; set; }
        public List<string>? Errors { get; set; }

        public void AddError(string error)
        {
            if (!string.IsNullOrWhiteSpace(error))
            {
                if (Errors == null)
                {
                    Errors = new();
                }

                Errors.Add(error);
            }
        }

        public static Result<T> Ok(T data, string? message = null)
        {
            return new Result<T>
            {
                Data = data,
                Success = true,
                Message = message
            };
        }
        public static Result<T> Fail(string? message, List<string>? errors = null)
        {
            return new Result<T>
            {
                Success = false,
                Message = message,
                Errors = errors ?? new List<string>()
            };
        }


    }
}
