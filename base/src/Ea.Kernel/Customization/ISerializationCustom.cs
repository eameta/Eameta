using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Customization
{
    /// <summary>
    /// 实现特殊序列化的客制化接口
    /// </summary>
    public interface ISerializationCustom
    {
        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="customItem"></param>
        void Deserialize(Kernel kernel, CustomItem customItem);

        /// <summary>
        /// 序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        string Serialize(Kernel kernel);
    }
}
