namespace Common_Utils.CommonTypes;

public class ApiResult<T>
{
    public bool flag { get; set; }
    public int code { get; set; }
    public string message { get; set; }
    public T? data { get; set; }
    /*public ApiResult()
    {
        
    }*/
    public ApiResult(bool flag, int code, string message, T? data)
    {
        this.flag = flag;
        this.code = code;
        this.message = message;
        this.data = data;
    }
    public ApiResult(bool flag, int code, string message)
    {
        this.flag = flag;
        this.code = code;
        this.message = message;
        
    }
}