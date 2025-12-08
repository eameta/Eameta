using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Json
{
    /// <summary>
    /// 在Json反序列化时分析目标对象类型的接口，用于简化去type-id属性，且目标类型为抽象类的情况
    /// </summary>
    public interface IJsonDeserializingTypeDetector
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="json"></param>
        /// <returns></returns>
        Type Detect(Kernel kernel, JsonDeserializer deserializer, JsonObject json);
    }
}
