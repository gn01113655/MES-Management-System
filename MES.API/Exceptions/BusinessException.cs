namespace MES.API.Exceptions
{
    public class BusinessException : Exception
    {
        public int StatusCode { get; }

        public BusinessException(string message, int statusCode)
            : base(message)
        {
            if (statusCode < 400 || statusCode > 599)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(statusCode),
                    "BusinessException 必須使用 HTTP 4xx 或 5xx 狀態碼。");
            }

            StatusCode = statusCode;
        }
    }
}