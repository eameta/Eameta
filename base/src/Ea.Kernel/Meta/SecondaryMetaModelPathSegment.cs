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
using Ea.Properties;
using Ea.Xml;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SecondaryMetaModelPathSegment
    {
        private readonly string segment;
        private readonly string property;
        private readonly string index;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="segment"></param>
        internal SecondaryMetaModelPathSegment(string segment)
        {
            this.segment = segment;

            int quoteBeginIndex = segment.IndexOf(MetaUtil.PATH_PROPERTY_INDEX_QUOTE_BEGIN, StringComparison.InvariantCulture);
            if (quoteBeginIndex < 0)
            {
                property = segment;
            }
            else
            {
                property = segment.Substring(0, quoteBeginIndex);
                index = segment.Substring(quoteBeginIndex + 1, segment.Length - quoteBeginIndex - 2);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="property"></param>
        /// <param name="index"></param>
        internal SecondaryMetaModelPathSegment(string property, string index)
        {
            this.property = property;
            this.index = index;
            segment = string.IsNullOrEmpty(index)
                             ? property
                             : string.Concat(property, MetaUtil.PATH_PROPERTY_INDEX_QUOTE_BEGIN, index, MetaUtil.PATH_PROPERTY_INDEX_QUOTE_END);
        }

        /// <summary>
        /// 片段内容
        /// </summary>
        public string Segment
        {
            get { return segment; }
        }

        /// <summary>
        /// 属性名
        /// </summary>
        public string Property
        {
            get { return property; }
        }

        /// <summary>
        /// 索引名
        /// </summary>
        public string Index
        {
            get { return index; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool HasIndex
        {
            get { return index != null; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return segment;
        }

        #region 根据上级模型获取本路径片段指向的模型

        /// <summary>
        /// 根据上级模型获取本路径片段指向的模型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        public IMetaModel Eval(IRunningContext runningContext, object instance)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(instance), instance);
            return InternalEval(runningContext, instance);
        }

        /// <summary>
        /// 根据上级模型获取本路径片段指向的模型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        internal IMetaModel InternalEval(IRunningContext runningContext, object instance)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
            Debug.AssertIsNotNull(instance);
#endif
            XmlClass xmlClass = XmlClass.GetPool(runningContext.Kernel).Get(instance.GetType());
            XmlProperty xmlProperty = xmlClass.Properties.Get(Property);
            object propertyValue = xmlProperty.GetValue(instance);

            if (HasIndex)
            {
                ISecondaryMetaModelEnumerable enumerable = propertyValue as ISecondaryMetaModelEnumerable;
                if (enumerable == null)
                {
                    throw new MetaException(Formatter.String(Resources.Ex_Ea_Meta_SecondaryMetaModelPathSegment_NotImplementSecondaryMetaModelEnumerable, propertyValue.GetType(), typeof(ISecondaryMetaModelEnumerable)));
                }
                try
                {
                    return enumerable.Get(Index);
                }
                catch(Exception ex)
                {
                    throw new MetaException(Formatter.String(Resources.Ex_Ea_MetaModelProviderManager_NotFoundSecondaryModelByIndex, propertyValue.GetType(), Index), ex);
                }
            }
            return (IMetaModel)propertyValue;
        }

        #endregion

        #region 根据上级模型创建本路径片段指向的模型

        /// <summary>
        /// 根据上级模型创建本路径片段指向的模型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        public IMetaModel Create(IRunningContext runningContext, object instance)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(instance), instance);

            if (HasIndex)
            {
                // 不支持自动创建
                throw new MetaException(Formatter.String(Resources.Ex_Ea_Meta_SecondaryMetaModelPathSegment_NotSupportCreate, instance.GetType()));
            }

            Kernel kernel = runningContext.Kernel;
            XmlClass xmlClass = XmlClass.GetPool(kernel).Get(instance.GetType());
            XmlProperty xmlProperty = xmlClass.Properties.Get(Property);

            object propertyValue = kernel.CreateInstance(xmlProperty.DataType);
            xmlProperty.SetValue(instance, propertyValue);
            return (IMetaModel)propertyValue;
        }

        #endregion

        #region 根据上级模型情况本路径片段指向的模型（清空属性或从集合中去掉）

        /// <summary>
        /// 根据上级模型情况本路径片段指向的模型（清空属性或从集合中去掉）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="instance"></param>
        public void Clear(IRunningContext runningContext, object instance)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(instance), instance);
            InternalClear(runningContext, instance);
        }

        /// <summary>
        /// 根据上级模型情况本路径片段指向的模型（清空属性或从集合中去掉）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="instance"></param>
        internal void InternalClear(IRunningContext runningContext, object instance)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
            Debug.AssertIsNotNull(instance);
#endif

            Kernel kernel = runningContext.Kernel;
            XmlClass xmlClass = XmlClass.GetPool(kernel).Get(instance.GetType());
            XmlProperty xmlProperty = xmlClass.Properties.Get(Property);

            if (HasIndex)
            {
                ISecondaryMetaModelEnumerable enumerable = xmlProperty.GetValue(instance) as ISecondaryMetaModelEnumerable;
                if (enumerable == null)
                {
                    throw new MetaException(Formatter.String(Resources.Ex_Ea_Meta_SecondaryMetaModelPathSegment_NotImplementSecondaryMetaModelEnumerable, xmlProperty.DataType));
                }
                enumerable.Remove(Index);
            }
            else
            {
                xmlProperty.SetValue(instance, null);
            }
        }

        #endregion

        #region 片段生成

        /// <summary>
        /// 
        /// </summary>
        /// <param name="property"></param>
        /// <returns></returns>
        public static SecondaryMetaModelPathSegment Create(string property)
        {
            ArgumentValidation.CheckVariableName(nameof(property), property);
            return new SecondaryMetaModelPathSegment(property, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="property"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public static SecondaryMetaModelPathSegment Create(string property, string index)
        {
            ArgumentValidation.CheckVariableName(nameof(property), property);
            MetaUtil.CheckSecondaryMetaModelPropertyIndex(nameof(index), index);
            return new SecondaryMetaModelPathSegment(property, index);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="property"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public static SecondaryMetaModelPathSegment Create(string property, int index)
        {
            ArgumentValidation.CheckVariableName(nameof(property), property);
            return new SecondaryMetaModelPathSegment(property, Plain.Serialize(index));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="property"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public static SecondaryMetaModelPathSegment Create(string property, Comb index)
        {
            ArgumentValidation.CheckVariableName(nameof(property), property);
            return new SecondaryMetaModelPathSegment(property, Plain.Serialize(index));
        }

        #endregion
    }
}
