namespace PumaGram.Api.Dtos.Common
{
    public class ResponseDto <T> //Esta diciendo de que tipo de dato se le dara se conoce como generico
    {
        public int StatusCode { get; set; }
        public bool Status { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }
}