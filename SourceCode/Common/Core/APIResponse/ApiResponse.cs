using Core.EnumModels;
using Core.Extensions;

namespace Common.Core.APIResponse
{
    public class ApiResponse : ApiResponse<bool>
    {
        public ApiResponse()
        {

        }

        protected ApiResponse(Enum code) : this(code, code.ToString())
        {
        }

        protected ApiResponse(Enum code, string message) : base(code.IsSuccessCode(), code, message)
        {
        }

        public new static ApiResponse Generate(Enum code)
        {
            return new ApiResponse(code);
        }

        public new static ApiResponse Generate(Enum code, string message)
        {
            return new ApiResponse(code, message);
        }


        public static implicit operator ApiResponse(Enum code)
        {
            return new ApiResponse(code);
        }

        public static implicit operator ApiResponse(bool status)
        {
            return new ApiResponse(status ? GeneralCode.Success : GeneralCode.NotSuccess);
        }
    }

    public interface IApiResponse
    {
        ApiResponseMetadata Metadata { get; set; }
    }

    public class ApiResponse<TData> : IApiResponse
    {
        public ApiResponseMetadata Metadata { get; set; }

        public TData Data { get; set; }

        public ApiResponse()
        {
        }

        protected ApiResponse(TData data, Enum code, string message)
        {
            Metadata = new ApiResponseMetadata
            {
                Code = code.GenerateString(),
                Message = message,
            };
            Data = data;
        }

        public static ApiResponse<TData> Generate(TData data, Enum code, string message)
        {
            return new ApiResponse<TData>(data, code, message);
        }

        public static ApiResponse<TData> Generate(TData data, Enum code)
        {
            return Generate(data, code, code.ToString());
        }

        public static ApiResponse<TData> Generate(TData data)
        {
            var code = data == null ? GeneralCode.NotSuccess : GeneralCode.Success;
            return Generate(data, code);
        }

        public static ApiResponse<TData> Generate(Enum code, string message)
        {
            var data = default(TData);
            if (typeof(TData) == typeof(bool))
            {
                data = (TData)(object)code.IsSuccessCode();
            }
            return Generate(data, code);
        }

        public static ApiResponse<TData> Generate(Enum code)
        {
            return Generate(code, code.ToString());
        }


        public static implicit operator ApiResponse<TData>((TData data, Enum code, string message) data)
        {
            return Generate(data.data, data.code, data.message);
        }

        public static implicit operator ApiResponse<TData>((TData data, Enum code) data)
        {
            return Generate(data.data, data.code);
        }

        public static implicit operator ApiResponse<TData>(TData data)
        {
            return Generate(data);
        }

        public static implicit operator ApiResponse<TData>(Enum code)
        {
            return Generate(code);
        }

        public static implicit operator ApiResponse<TData>(StatusResult<TData> data)
        {
            if (!string.IsNullOrWhiteSpace(data.Message))
            {
                return Generate(data.Data, data.Status, data.Message);
            }
            else
            {
                return Generate(data.Data, data.Status);
            }
        }
    }

    public class ApiResponseEnumerable<T>
    {
        public int Length { get; set; }
        public int FromIndex { get; set; }
        public int ToIndex { get; set; }
        public T[] DataPage { get; set; }
    }

    public class ApiResponseMetadata
    {
        public bool IsSuccess => Code == EnumExtension.SUCCESS_CODE;
        public string Code { get; set; }
        public string Message { get; set; }
        public string RequestId { get; set; }
    }
}