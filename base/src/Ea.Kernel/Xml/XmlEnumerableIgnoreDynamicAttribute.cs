using System;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public class XmlEnumerableIgnoreDynamicAttribute : Attribute
    {
        private readonly Type predictType;

        /// <summary>
        /// 动态条件忽略枚举型属性的符合条件的项
        /// </summary>
        /// <param name="predictType"></param>
        public XmlEnumerableIgnoreDynamicAttribute(Type predictType)
        {
            this.predictType = predictType;
        }

        /// <summary>
        /// 实现 <see cref="IXmlEnumerableIgnoreDynamicPredict"/> 接口的判断器
        /// </summary>
        public Type PredictType
        {
            get { return predictType; }
        }
    }
}