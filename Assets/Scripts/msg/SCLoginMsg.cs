using Newtonsoft.Json;
using System;

public class SCLoginMsg
{
    [JsonConstructor]
    public SCLoginMsg()
    {
        // 空构造函数即可
    }


    public long id;

    public String name;
    // 0 表示登陆成功
    public int errorCode;

}
