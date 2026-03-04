using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 控件属性动态忽略判断器接口
    /// </summary>
    public interface IControlPropertyIgnoreDynamicPredict
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="controlAnatomy"></param>
        /// <param name="propertyAnatomy"></param>
        /// <param name="instance"></param>
        /// <param name="propertyValue"></param>
        /// <returns>是否忽略</returns>
        bool Predict(IRunningContext runningContext, ControlAnatomy controlAnatomy, ControlValuePropertyAnatomy propertyAnatomy, Control instance, object propertyValue);
    }
}
