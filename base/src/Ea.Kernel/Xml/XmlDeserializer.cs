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

using Ea.Properties;
using Quartz.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml;

namespace Ea.Xml
{
    /// <summary>
    /// XML反序列化器
    /// </summary>
    public sealed class XmlDeserializer
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly XmlClassPool classPool;
        private readonly IXmlDeserializingListener listener;
        private readonly XmlDeserializationOptions options;
        private readonly List<Exception> exceptions = new List<Exception>();

        /// <summary>
        /// XML反序列化器
        /// </summary>
        /// <param name="classPool"></param>
        public XmlDeserializer(XmlClassPool classPool)
        {
            ArgumentValidation.CheckNull(nameof(classPool), classPool);
            this.classPool = classPool;
            options = XmlDeserializationOptions.CreateDefault();
        }

        /// <summary>
        /// XML反序列化器
        /// </summary>
        /// <param name="classPool"></param>
        /// <param name="options"></param>
        /// <param name="listener"></param>
        public XmlDeserializer(XmlClassPool classPool, XmlDeserializationOptions options, IXmlDeserializingListener listener)
        {
            ArgumentValidation.CheckNull(nameof(classPool), classPool);
            this.classPool = classPool;
            this.listener = listener;
            this.options = options ?? XmlDeserializationOptions.CreateDefault();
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
        public IXmlDeserializingListener Listener
        {
            get { return listener; }
        }

        /// <summary>
        /// 
        /// </summary>
        public XmlDeserializationOptions Options
        {
            get { return options; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool HasException
        {
            get { return exceptions.Count > 0; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IList<Exception> GetExceptions()
        {
            return exceptions.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="exception"></param>
        public void RegisterException(Exception exception)
        {
            if (exception != null)
            {
                exceptions.Add(exception);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xml"></param>
        /// <returns></returns>
        public T Deserialize<T>(Kernel kernel, string xml)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckEmpty(nameof(xml), xml);
            try
            {
                return (T)InternalDeserialize(kernel, XmlReader.Create(new StringReader(RemoveBom(xml))), typeof(T));
            }
            catch (Exception ex)
            {
                Logger.Error($"Xml反序列化异常：{xml}", ex);
                throw;
            }
        }

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xml"></param>
        /// <returns></returns>
        public object Deserialize(Kernel kernel, string xml)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckEmpty(nameof(xml), xml);
            try
            {
                return InternalDeserialize(kernel, XmlReader.Create(new StringReader(RemoveBom(xml))));
            }
            catch(Exception ex)
            {
                Logger.Error($"Xml反序列化异常：{xml}", ex);
                throw;
            }
        }

        /// <summary>
        /// 移除UTF-8 BOM
        /// </summary>
        /// <param name="xml"></param>
        /// <returns></returns>
        private static string RemoveBom(string xml)
        {
            if (string.IsNullOrEmpty(xml))
                return xml;

            // 移除 UTF-8 BOM（如果存在）
            // 注意：这里不能用xml.StartsWith("\uFEFF")来判断，因为在默认的中文环境中\uFEFF被视为“可忽略的格式字符”
            // 用xml.StartsWith("\uFEFF", StringComparison.Ordinal)序数词方式可以得到正确结果。
            // 获取直接用字符比较也可以。
            if (xml[0] == '\uFEFF') // Unicode BOM as char
                xml = xml.Substring(1);

            return xml;

            // 或者更通用：移除常见空白字符（包括零宽空格等）
            //.Trim('\0', '\uFEFF', ' ', '\r', '\n', '\t');
        }

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlReader"></param>
        /// <returns></returns>
        public object Deserialize(Kernel kernel, XmlReader xmlReader)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(xmlReader), xmlReader);
            return InternalDeserialize(kernel, xmlReader);
        }

        /// <summary>
        /// 反序列化（根对象已创建）
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlReader"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        public object Deserialize(Kernel kernel, XmlReader xmlReader, object instance)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(xmlReader), xmlReader);
            ArgumentValidation.CheckNull(nameof(instance), instance);
            return InternalDeserialize(kernel, xmlReader, instance);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlReader"></param>
        /// <returns></returns>
        internal object InternalDeserialize(Kernel kernel, XmlReader xmlReader)
        {
            return InternalDeserialize(kernel, xmlReader, null);
        }

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlReader"></param>
        /// <param name="possibleType">可选的候选类型（调用方已声明的目标类型），用于 type-id 缺失或不可识别时按元素名定位</param>
        /// <returns></returns>
        internal object InternalDeserialize(Kernel kernel, XmlReader xmlReader, Type possibleType)
        {
            do
            {
                if (xmlReader.IsStartElement())
                {
                    break;
                }
            } while (xmlReader.Read());

            // 根据Xml上声明的数据类型Id来获取类型对应的XmlClass
            XmlClass xmlClass = null;
            Exception typeIdException = null;
            string typeIdString = xmlReader.GetAttribute(XmlClass.PROPERTY_TYPE_ID);
            try
            {
                if (typeIdString == null)
                {
                    throw new XmlException(Resources.Ex_Ea_Xml_XmlDeserializer_TypeIdIsNull);
                }
                Comb typeId = Plain.DeserializeComb(typeIdString);
                xmlClass = classPool.Get(typeId);
            }
            catch (Exception ex)
            {
                // type-id 缺失、格式非法或未注册时，回退到按类型名定位
                typeIdException = ex;
            }

            if (xmlClass == null)
            {
                // 优先在调用方声明的类型范围内按根元素名匹配
                if (possibleType != null)
                {
                    XmlClass possibleXmlClass;
                    if (classPool.TryGetByName(xmlReader.Name, possibleType, out possibleXmlClass))
                    {
                        xmlClass = possibleXmlClass;
                    }
                }

                // 再在整个类型池内按根元素名唯一匹配
                if (xmlClass == null)
                {
                    XmlClass namedXmlClass;
                    if (classPool.TryGetByName(xmlReader.Name, out namedXmlClass))
                    {
                        xmlClass = namedXmlClass;
                    }
                }

                // 最后退回调用方声明的具体类型
                if (xmlClass == null && possibleType != null && !possibleType.IsAbstract)
                {
                    XmlClass possibleXmlClass;
                    if (classPool.TryGet(possibleType, out possibleXmlClass))
                    {
                        xmlClass = possibleXmlClass;
                    }
                }
            }

            if (xmlClass == null)
            {
                throw new XmlException(String.Format("无法分析Xml标签{0}的反序列化类型", xmlReader.Name), typeIdException);
            }

            Stack<object> deserializeStack = new Stack<object>();
            object instance = kernel.CreateInstance(xmlClass.Type);
            if (listener == null)
            {
                xmlClass.InternalDeserialize(kernel, this, xmlReader, deserializeStack, instance);
            }
            else
            {
                if (listener.IsInvokeCustomDeserializing)
                {
                    listener.CustomDeserialize(kernel, this, xmlClass, xmlReader, deserializeStack, instance);
                }
                else
                {
                    if (listener.IsInvokeObjectCreated)
                    {
                        listener.ObjectCreated(kernel, this, xmlReader, deserializeStack, instance);
                    }
                    xmlClass.InternalDeserialize(kernel, this, xmlReader, deserializeStack, instance);
                }
            }

            return instance;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlReader"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        internal object InternalDeserialize(Kernel kernel, XmlReader xmlReader, object instance)
        {
            do
            {
                if (xmlReader.IsStartElement())
                {
                    break;
                }
            } while (xmlReader.Read());

            XmlClass xmlClass = classPool.Get(instance.GetType());

            // 验证实例类型与Xml上声明的数据类型是否一致
            // type-id 缺失、格式非法或未注册时，以已创建的实例类型为准
            string typeIdString = xmlReader.GetAttribute(XmlClass.PROPERTY_TYPE_ID);
            if (!String.IsNullOrEmpty(typeIdString))
            {
                XmlClass declaredXmlClass;
                if (XmlTypeResolver.TryGetByTypeId(classPool, typeIdString, out declaredXmlClass) && xmlClass.Id != declaredXmlClass.Id)
                {
                    throw new XmlException(Formatter.String(Resources.Ex_Ea_Xml_XmlDeserializer_InstanceTypeIsNotMatch, instance.GetType(), typeIdString));
                }
            }

            xmlClass.InternalDeserialize(kernel, this, xmlReader, new Stack<object>(), instance);

            return instance;
        }
    }
}