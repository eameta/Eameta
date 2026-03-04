using System;

namespace Ea.Xml
{
    /// <summary>
    /// 动态条件忽略相关属性，需要实现 <see cref="IXmlIgnoreDynamicPredict"/> 接口的判断器
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public class XmlIgnoreDynamicAttribute : Attribute
    {
        private readonly Type predictType;

        /// <summary>
        /// 动态条件忽略相关属性，需要实现 <see cref="IXmlIgnoreDynamicPredict"/> 接口的判断器
        /// </summary>
        /// <param name="predictType"></param>
        public XmlIgnoreDynamicAttribute(Type predictType)
        {
            this.predictType = predictType;
        }

        /// <summary>
        /// 实现 <see cref="IXmlIgnoreDynamicPredict"/> 接口的判断器
        /// </summary>
        public Type PredictType
        {
            get { return predictType; }
        }
    }
}