using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class XmlCloner
    {
        private readonly XmlClassPool classPool;
        private readonly IXmlCloningListener listener;
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="classPool"></param>
        public XmlCloner(XmlClassPool classPool)
        {
            this.classPool = classPool;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="classPool"></param>
        /// <param name="listener"></param>
        public XmlCloner(XmlClassPool classPool, IXmlCloningListener listener)
        {
            this.classPool = classPool;
            this.listener = listener;
        }

        /// <summary>
        /// 
        /// </summary>
        public XmlClassPool ClassPool
        {
            get { return classPool; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IXmlCloningListener Listener
        {
            get { return listener; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        public object Clone(Kernel kernel, object source)
        {
            ArgumentValidation.CheckNull("kernel", kernel);
            ArgumentValidation.CheckNull("source", source);
            return InternalClone(kernel, source);
        }

        /// <summary>
        /// 采用Xml反序列化的方式克隆（深度克隆）
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        internal object InternalClone(Kernel kernel, object source)
        {
            XmlClass xmlClass = classPool.Get(source.GetType());
            object target = kernel.CreateInstance(xmlClass.Type);
            xmlClass.InternalClone(kernel, this, source, target);
            return target;
        }
    }
}
