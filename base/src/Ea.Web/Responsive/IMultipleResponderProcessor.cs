using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 多响应者处理器，用于在加载多响应者后执行处理动作，如：生成按字段名检索多响应者的字典，并放入缓存中方便按字段名查找
    /// </summary>
    public interface IMultipleResponderProcessor
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="items"></param>
        /// <param name="responders"></param>
        void Process(IRunningContext runningContext, Dictionary<string, object> items, ICollection<Responder> responders);
    }
}
