using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface ISingletonMetaModelService<T> : ISingletonMetaModelService where T : class, ISingletonMetaModel, new()
    {
        /// <summary>
        /// 
        /// </summary>
        T Model { get; }
    }

    /// <summary>
    /// 
    /// </summary>
    public interface ISingletonMetaModelService : IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        ISingletonMetaModel SingletonMetaModel { get; }
    }
}
