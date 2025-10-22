namespace Logica.Util
{
    public class Result<T>
    {
        public bool IsSuccess { get; private set; }
        public string Message { get; private set; }
        public T Data { get; private set; }

        private Result(bool success, T data, string message)
        {
            IsSuccess = success;
            Data = data;
            Message = message;
        }

        // 🔹 Éxito sin mensaje
        public static Result<T> Success(T data) =>
            new Result<T>(true, data, null);

        // 🔹 Éxito con mensaje
        public static Result<T> Success(T data, string message) =>
            new Result<T>(true, data, message);

        // 🔹 Falla con mensaje
        public static Result<T> Fail(string message) =>
            new Result<T>(false, default(T), message);
    }
}
