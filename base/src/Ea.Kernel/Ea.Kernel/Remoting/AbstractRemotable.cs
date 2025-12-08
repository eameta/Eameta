using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Remoting
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public abstract class AbstractRemotable : MarshalByRefObject, IRemotable
    {
        /// <summary>
        /// 获取远程对象的特征文本
        /// </summary>
        /// <returns></returns>
        public virtual string GetFeature()
        {
            return RemoteUtil.GetFeature(GetType());
        }
    }
}
