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

namespace Ea.Data
{
    /// <summary>
    /// 层叠数据资源，用于描述<see cref="DataContext"/>。
    /// </summary>
    public sealed class DataResource
    {
        /// <summary>
        /// 多数据项的索引数
        /// </summary>
        public const string NAME_MULTI_INDEX = "MultiIndex";

        private DataItemResourceCollection items;
        private DataItemResourceCollection multiItems;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ownerId"></param>
        public DataResource(Comb ownerId)
        {
            ChangeOwnerId(ownerId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ownerId"></param>
        /// <param name="parent"></param>
        /// <param name="creatingType"></param>
        public DataResource(Comb ownerId, DataResource parent, DataResourceCreatingType creatingType) : this(ownerId, parent, creatingType, null)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ownerId"></param>
        /// <param name="parent"></param>
        /// <param name="creatingType"></param>
        /// <param name="mapping"></param>
        public DataResource(Comb ownerId, DataResource parent, DataResourceCreatingType creatingType, DataResourceMapping mapping) : this(ownerId)
        {
            if (mapping != null)
            {
                Mapping = mapping;
            }

            Parent = parent;
            CreatingType = creatingType;

            // 处理展平的情况
            if (creatingType == DataResourceCreatingType.InheritFlatten)
            {
                DataResource needFlatten = parent;
                while (needFlatten != null)
                {
                    // 当前资源的继承方式不是直接继承时，不在继续向上展平
                    if (needFlatten.CreatingType != DataResourceCreatingType.Inherit)
                    {
                        break;
                    }

                    // 递归向上展平所有直接继承方式的上级数据资源
                    needFlatten = needFlatten.Parent;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public void ChangeOwnerId(Comb value)
        {
            OwnerId = value;
            OwnerIdString = value.ToString();
        }

        /// <summary>
        /// 拥有者标识（比如控件、侦听器等元模型的标识）
        /// </summary>
        public Comb OwnerId
        {
            get;
            private set;
        }

        /// <summary>
        /// 拥有者标识的文本形式，方便计算
        /// </summary>
        public string OwnerIdString
        {
            get;
            private set;
        }

        /// <summary>
        /// 父级数据资源
        /// </summary>
        public DataResource Parent
        {
            get;
        }

        /// <summary>
        /// 映射转换（可用于片段布局的情况）
        /// </summary>
        public DataResourceMapping Mapping
        {
            get;
            private set;
        }

        /// <summary>
        /// 继承方式（对父级数据资源的继承方式）
        /// </summary>
        public DataResourceCreatingType CreatingType
        {
            get;
        }

        /// <summary>
        /// 数据项资源集合
        /// </summary>
        public DataItemResourceCollection Items
        {
            get { return items ??= new DataItemResourceCollection(this, false); }
        }

        /// <summary>
        /// 多数据项资源集合
        /// </summary>
        public DataItemResourceCollection MultiItems
        {
            get { return multiItems ??= new DataItemResourceCollection(this, true); }
        }

        /// <summary>
        /// 调试辅助信息
        /// </summary>
        public string DebugInfo
        {
            get;
            set;
        }

        #region 快捷方法

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public DataResource Add<T>()
        {
            Items.Add<T>();
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="displayName"></param>
        /// <returns></returns>
        public DataResource Add<T>(MultilingualText displayName)
        {
            Items.Add<T>().AddDisplayName(displayName);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public DataResource Add<T>(string key)
        {
            Items.Add<T>(key);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="displayName"></param>
        /// <returns></returns>
        public DataResource Add<T>(string key, MultilingualText displayName)
        {
            Items.Add<T>(key).AddDisplayName(displayName);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="displayName"></param>
        /// <param name="specs"></param>
        /// <returns></returns>
        public DataResource Add<T>(string key, MultilingualText displayName, params object[] specs)
        {
            Items.Add<T>(key).AddDisplayName(displayName).AddSpecs(specs);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="specs"></param>
        /// <returns></returns>
        public DataResource Add<T>(string key, params object[] specs)
        {
            Items.Add<T>(key).AddSpecs(specs);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="specs"></param>
        /// <returns></returns>
        public DataResource Add<T>(params object[] specs)
        {
            Items.Add<T>(String.Empty).AddSpecs(specs);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="key"></param>
        /// <param name="displayName"></param>
        public void Add(Type dataType, string key, MultilingualText displayName)
        {
            DataItemResource dataItemResource = new DataItemResource(false, OwnerId, dataType, key, null);
            if (displayName != null)
            {
                dataItemResource.AddDisplayName(displayName);
            }
            Items.Add(dataItemResource);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public DataResource AddMulti<T>()
        {
            MultiItems.Add<T>();
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="displayName"></param>
        /// <returns></returns>
        public DataResource AddMulti<T>(MultilingualText displayName)
        {
            MultiItems.Add<T>().AddDisplayName(displayName);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public DataResource AddMulti<T>(string key)
        {
            MultiItems.Add<T>(key);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="displayName"></param>
        /// <returns></returns>
        public DataResource AddMulti<T>(string key, MultilingualText displayName)
        {
            MultiItems.Add<T>(key).AddDisplayName(displayName);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="specs"></param>
        /// <returns></returns>
        public DataResource AddMulti<T>(params object[] specs)
        {
            MultiItems.Add<T>(String.Empty).AddSpecs(specs);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="specs"></param>
        /// <returns></returns>
        public DataResource AddMulti<T>(string key, params object[] specs)
        {
            MultiItems.Add<T>(key).AddSpecs(specs);
            return this;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public string Inspect()
        {
            IndentStringWriter writer = new IndentStringWriter(new StringBuilder(), "    ");
            Inspect(null, writer);
            return writer.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public string Inspect(IRunningContext runningContext)
        {
            IndentStringWriter writer = new IndentStringWriter(new StringBuilder(), "    ");
            Inspect(runningContext, writer);
            return writer.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        public void Inspect(IRunningContext runningContext, IndentStringWriter writer)
        {
            writer.WriteLine("# {0} # {1} (-:{2}, =:{3}) {4}", OwnerIdString, CreatingType, items == null ? 0 : items.Count, multiItems == null ? 0 : multiItems.Count, DebugInfo);
            writer.Indent();
            try
            {
                foreach (DataItemResource dir in Items)
                {
                    dir.Inspect(runningContext, writer);
                }

                foreach (DataItemResource dir in MultiItems)
                {
                    dir.Inspect(runningContext, writer);
                }

                if (Parent != null)
                {
                    writer.Indent();
                    try
                    {
                        Parent.Inspect(runningContext, writer);
                    }
                    finally
                    {
                        writer.Unindent();
                    }
                }
            }
            finally
            {
                writer.Unindent();
            }
        }
    }
}