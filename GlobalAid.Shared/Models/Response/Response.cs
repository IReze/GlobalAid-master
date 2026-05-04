
namespace GlobalAid.Shared.Models.Response
{
    public class SimpleResponse
    {
        public bool Exito { get; set; }
        public string? Mensaje { get; set; }


    }

    public class Apiresponse<T> : SimpleResponse where T : new()
    {
        public Apiresponse()
        {
            this.data = new T();
        }
        public T data { get; set; }
    }

    public class IdResponse
    {
        public Guid Id { get; set; }
    }
}
