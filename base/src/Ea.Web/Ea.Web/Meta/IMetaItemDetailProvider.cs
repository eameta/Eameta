using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Meta
{
    /// <summary>
    /// 元数据项详情页面提供者（提供地址），本接口用于依赖反转
    /// </summary>
    public interface IMetaItemDetailProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModelSource"></param>
        /// <param name="metaModelKey"></param>
        /// <returns></returns>
        UrlBuilder Create(IRunningContext runningContext, MetaModelSource metaModelSource, MetaModelKey metaModelKey);
    }
}
