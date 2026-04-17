// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
