using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Vale.Employer.Common
{
    public class SResponse<T>
    {
        public bool Success { get; set; } = true;
        public string Code { get; set; } = "00";
        public string Message { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public T Data { get; set; }

        public SResponse() { }

        public SResponse(string message)
        {
            Message = message;
        }

        public SResponse(string message, T data)
        {
            Message = message;
            Data = data;
        }

        public SResponse(string code, string message, T data, bool success = true)
        {
            Code = code;
            Message = message;
            Data = data;
            Success = success;
        }

        public static SResponse<T> Succeed(string message, T data) =>
            new("00", message, data, true);

        public static SResponse<T> Fail(string code, string message) =>
            new(code, message, default, false);
    }

}
