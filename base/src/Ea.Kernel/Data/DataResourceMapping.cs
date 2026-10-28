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
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 数据资源映射，把一种数据资源转换为另一种数据资源（数据类型不变）
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("9a6d7a03-eca5-411b-abcc-6d7731e72815")] //037a6d9aa5ec1b41abcc6d7731e72815
    public sealed class DataResourceMapping: SecondaryMetaModel, IXmlIgnoreDynamic
    {
        private DataItemResourceMappingCollection items;
        private DataItemResourceMappingCollection multiItems;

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
        /// 数据项映射资源集合
        /// </summary>
        public DataItemResourceMappingCollection Items
        {
            get { return items ??= new DataItemResourceMappingCollection(this, false); }
        }

        /// <summary>
        /// 数据项映射资源集合
        /// </summary>
        public DataItemResourceMappingCollection MultiItems
        {
            get { return multiItems ??= new DataItemResourceMappingCollection(this, true); }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsEmpty
        {
            get => (items == null || Items.Count == 0) && (multiItems == null || MultiItems.Count == 0);
        }

        #region 对比声明处理

        /// <summary>
        /// 对比声明处理：与声明对比，少的补上，多余的去掉
        /// </summary>
        /// <param name="drd"></param>
        public void CompareAndChange(DataResourceDeclaration drd)
        {
            ArgumentValidation.CheckNull(nameof(drd), drd);

            var results = Compare(this, drd);
            Items.Clear();
            MultiItems.Clear();

            foreach(var item in results.Item1)
            {
                Items.Add(item);
            }

            foreach(var item in results.Item2)
            {
                MultiItems.Add(item);
            }
        }

        /// <summary>
        /// 对比映射和声明，返回与声明一一匹配的映射数据项集合和映射多数据项集合
        /// </summary>
        /// <param name="mapping"></param>
        /// <param name="declaration"></param>
        /// <returns></returns>
        public static (List<DataItemResourceMapping>, List<DataItemResourceMapping>) Compare(DataResourceMapping mapping, DataResourceDeclaration declaration)
        {
            List<DataItemResourceMapping> items = new List<DataItemResourceMapping>(),
                multiItems = new List<DataItemResourceMapping>();

            foreach (DataItemResourceDeclaration dird in declaration.Items)
            {
                DataItemResourceMapping dirm;
                if (!mapping.Items.TryGetByMappedItemKey(dird.Type, dird.ItemKey, out dirm))
                {
                    dirm = new DataItemResourceMapping()
                    {
                        Id = Comb.NewComb(),
                        IsMulti = dird.IsMulti,
                        MappedType = dird.Type,
                        MappedOwnerId = declaration.OwnerId,
                        MappedItemKey = dird.ItemKey
                    };
                }

                items.Add(dirm);
            }

            foreach (DataItemResourceDeclaration dird in declaration.MultiItems)
            {
                DataItemResourceMapping dirm;
                if (!mapping.MultiItems.TryGetByMappedItemKey(dird.Type, dird.ItemKey, out dirm))
                {
                    dirm = new DataItemResourceMapping()
                    {
                        Id = Comb.NewComb(),
                        IsMulti = dird.IsMulti,
                        MappedType = dird.Type,
                        MappedOwnerId = declaration.OwnerId,
                        MappedItemKey = dird.ItemKey
                    };
                }

                multiItems.Add(dirm);
            }

            return (items, multiItems);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Inspect()
        {
            return $"{Items.Count}, {MultiItems.Count}";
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
        bool IXmlIgnoreDynamic.IsXmlIgnore
        {
            get => IsEmpty;
        }
    }
}
