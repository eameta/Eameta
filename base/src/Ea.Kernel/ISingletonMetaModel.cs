using System;

namespace Ea
{
    /// <summary>
    /// 单键元模型（仅有一个实例的主要元模型）
    /// </summary>
    public interface ISingletonMetaModel : IPrimaryMetaModel
    {
        /// <summary>
        /// 是否为空模型（即使没有元数据，单件元模型也会自动产生空模型，所以需要标明这种空模型）
        /// </summary>
        bool IsEmpty { get; }
    }
}