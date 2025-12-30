using System;
using System.Collections.Generic;

namespace ShippingMode.Server.IConfiguration
{
    public interface IConfiguration
    {
        string Read(string key);
        bool Write(string key, string value);
        bool ContainsKey(string key);
        Dictionary<string, string> GetAllSettings();
        bool DeleteKey(string key);
    }
}
