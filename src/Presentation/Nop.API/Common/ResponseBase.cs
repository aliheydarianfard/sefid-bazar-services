using System.Net;
using static LinqToDB.Reflection.Methods.LinqToDB.Insert;

namespace Nop.API
{
    public class ResponseBase<T>
    {
        public string Message { get; set; }
        public bool Succeeded { get; set; }
        public T Data { get; set; }
        public HttpStatusCode Code { get; set; }
    }
    public class PageResponseBase<T>: ResponseBase<T>
    {
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public int TotalCount { get; set; }
        public int TotalPage { get; set; }
    }
    public class NotFound : ResponseBase<bool>
    {
        public NotFound()
        {
            Succeeded = false;
            Code = HttpStatusCode.NotFound;

        }
    }
}
