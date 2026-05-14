using Core.EnumModels;

namespace Common.Core.APIResponse
{
    public abstract class StatusResultBase
    {
        public Enum Status { get; set; }
        public string Message { get; set; }
    }

    public class StatusResult<TData> : StatusResultBase
    {
        public TData Data { get; set; }

        public StatusResult()
        {
        }

        protected StatusResult((TData data, Enum status) data)
        {
            Status = data.status;
            Data = data.data;
        }

        protected StatusResult(TData data, Enum status)
        {
            Status = status;
            Data = data;
        }

        protected StatusResult(TData data)
        {
            Status = GeneralCode.Success;
            Data = data;
            Message = Status.ToString();
        }

        protected StatusResult(Enum status)
        {
            Status = status;
        }

        protected StatusResult(Enum status, string message)
        {
            Status = status;
            Message = message;
        }

        public void Deconstruct(out Enum status, out TData data)
        {
            status = Status;
            data = Data;
        }

        public static StatusResult<TData> Generate(TData data, Enum status)
        {
            return new StatusResult<TData>(data, status);
        }

        public static StatusResult<TData> Generate(TData data)
        {
            return new StatusResult<TData>(data);
        }

        public static StatusResult<TData> Generate(Enum status)
        {
            return new StatusResult<TData>(status);
        }

        public static StatusResult<TData> GenerateNotSuccess()
        {
            return Generate(GeneralCode.NotSuccess);
        }


        public static implicit operator StatusResult<TData>((TData data, Enum status) data)
        {
            return new StatusResult<TData>(data);
        }

        public static implicit operator StatusResult<TData>(TData data)
        {
            return new StatusResult<TData>(data);
        }

        public static implicit operator StatusResult<TData>(Enum status)
        {
            return new StatusResult<TData>(status);
        }

        public static implicit operator StatusResult<TData>((Enum status, string message) data)
        {
            return new StatusResult<TData>(data.status, data.message);
        }


        public static implicit operator Enum(StatusResult<TData> status)
        {
            return status.Status;
        }

        public static implicit operator TData(StatusResult<TData> status)
        {
            return status.Data;
        }

    }
}