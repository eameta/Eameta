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

using Ea.Expressive;
using Ea.Globalization;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 声明层叠数据资源
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("234f7a03-f980-42bd-ae51-7da293364ec6")] //037a4f2380f9bd42ae517da293364ec6
    public sealed class DataResourceDeclaration: SecondaryMetaModel, IXmlIgnoreDynamic, IMetaModelEasyExpressionResource
    {
        private DataItemResourceDeclarationCollection items;
        private DataItemResourceDeclarationCollection multiItems;

        /// <summary>
        /// 数据资源的OwnerId，用于创建数据资源时使用
        /// </summary>
        [XmlIgnore]
        public Comb OwnerId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public string PropertyName
        {
            get;
            set;
        }

        /// <summary>
        /// 数据项资源集合
        /// </summary>
        public DataItemResourceDeclarationCollection Items
        {
            get { return items ??= new DataItemResourceDeclarationCollection(this, false); }
        }

        /// <summary>
        /// 启用多数据
        /// </summary>
        [XmlIgnore]
        public bool MultiEnable
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 多数据项资源集合
        /// </summary>
        public DataItemResourceDeclarationCollection MultiItems
        {
            get { return multiItems ??= new DataItemResourceDeclarationCollection(this, true); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataResource"></param>
        public void AddToResource(IRunningContext runningContext, DataResource dataResource)
        {
            foreach(DataItemResourceDeclaration dird in Items)
            {
                DataItemResource dir = dird.CreateDataItemResource(runningContext, OwnerId);
                dataResource.Items.Add(dir);
            }

            foreach(DataItemResourceDeclaration dird in MultiItems)
            {
                DataItemResource dir = dird.CreateDataItemResource(runningContext, OwnerId);
                dataResource.MultiItems.Add(dir);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        public void AddToResource(IRunningContext runningContext, ExpressionResource expressionResource)
        {
            expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext));
        }

        /// <summary>
        /// 收集映射涉及的数据（用于下一步执行装填时恢复现场）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public PlainDictionary CollectValues(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            PlainDictionary keyValues = new();
            foreach (DataItemResourceDeclaration dird in Items)
            {
                string globalName = DataItemResource.BuildGlobalNameInternal(false, OwnerId, dird.Type, dird.ItemKey);
                if (expressionContext.VariableSources.TryGet(runningContext, globalName, out IVariableSource vs))
                {
                    keyValues[globalName] = vs.Id;
                }
                else if (expressionContext.Parameters.TryGet(runningContext, globalName, out object value))
                {
                    keyValues[globalName] = value;
                }
            }
            return keyValues;
        }

        /// <summary>
        /// 目标数据资源是否与当前数据资源声明匹配
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetDataResource"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public bool IsMatch(IRunningContext runningContext, DataResource targetDataResource, Func<DataItemResource, DataItemResourceDeclaration, bool> handler)
        {
            // 匹配多数据项资源集合
            foreach (DataItemResourceDeclaration dird in MultiItems)
            {
                if (!targetDataResource.MultiItems.IsMatch(dird, handler))
                {
                    return false;
                }
            }

            // 匹配单数据项资源集合
            foreach (DataItemResourceDeclaration dird in Items)
            {
                if (!targetDataResource.Items.IsMatch(dird, handler))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(PropertyName);
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsEmpty
        {
            get => (items == null || Items.Count == 0) && (multiItems == null || MultiItems.Count == 0);
        }

        /// <summary>
        /// 
        /// </summary>
        bool IXmlIgnoreDynamic.IsXmlIgnore
        {
            get => IsEmpty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Initialize(IRunningContext runningContext)
        {
            Items.Initialize(runningContext);
            MultiItems.Initialize(runningContext);
        }

        #region IMetaModelEasyExpressionResource 成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="globalName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        bool IMetaModelEasyExpressionResource.TryGetDataItemResource(string globalName, out DataItemResource value)
        {
            return Items.TryGetDataItemResource(globalName, out value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<DataItemResource> IMetaModelEasyExpressionResource.GetDataItemResourceEnumerator()
        {
            return Items.GetDataItemResourceEnumerator();
        }

        #endregion
    }
}