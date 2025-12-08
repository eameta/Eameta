using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPresenceKeyService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        ICollection<PresenceKey> Keys { get; }

        /// <summary>
        /// 获取指定类型的所有布局标识
        /// </summary>
        /// <param name="type">布局标识类型</param>
        /// <returns></returns>
        IList<PresenceKey> GetAll(Type type);

        /// <summary>
        /// 获取指定类型的所有布局标识
        /// </summary>
        /// <typeparam name="T">布局标识类型</typeparam>
        /// <returns></returns>
        IList<T> GetAll<T>() where T: PresenceKey;
    }
}
