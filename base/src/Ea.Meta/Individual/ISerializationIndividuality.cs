using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Individual
{
    /// <summary>
    /// 实现特殊序列化的个性化接口
    /// </summary>
    public interface ISerializationIndividuality
    {
        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="bentitySpec"></param>
        /// <param name="data"></param>
        void Deserialize(Kernel kernel, IndividualityBentitySpec bentitySpec, Edata data);

        /// <summary>
        /// 序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        string Serialize(Kernel kernel);
    }
}
