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

using Ea.Authorization;
using Ea.Individual;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Ea.Web.UI
{
    /// <summary>
    /// 表格个性化
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("2c468e03-6b9b-4002-a7d0-ba282b1fd079")] //038e462c9b6b0240a7d0ba282b1fd079
    public sealed class TableIndividuality: Individuality
    {
        private TableIndividualityColumnCollection columns;

        /// <summary>
        /// 列集合
        /// </summary>
        public TableIndividualityColumnCollection Columns
        {
            get { return columns ??= new TableIndividualityColumnCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public int FrozenLeftColCount
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int FrozenRightColCount
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [Obsolete]
        public bool FrozenFootEnable
        {
            get;
            set;
        }

        /// <summary>
        /// 列是否支持个性化（设计标识已固化、允许个性化且设计时可见）
        /// </summary>
        /// <param name="column"></param>
        /// <returns></returns>
        public static bool IsIndividualizable(TableColumn column)
        {
            return column != null
                && column.DesignIdIsAssigned
                && column.EnableIndividuality
                && column.Visible;
        }

        /// <summary>
        /// 列是否显示。没有个性化记录的新列默认显示，避免布局新增列后消失。
        /// </summary>
        /// <param name="designId"></param>
        /// <returns></returns>
        public bool IsColumnVisible(Comb designId)
        {
            return !Columns.TryGet(designId, out TableIndividualityColumn column) || column.Visible;
        }

        /// <summary>
        /// 获取显示列的设计标识（按保存顺序）
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Comb> GetVisibleColumnDesignIds()
        {
            foreach (TableIndividualityColumn column in Columns)
            {
                if (column.Visible)
                {
                    yield return column.DesignId;
                }
            }
        }

        /// <summary>
        /// 按当前实际存在的列重建个性化记录
        /// </summary>
        /// <param name="table"></param>
        /// <param name="visibleDesignIds"></param>
        public void SetVisibleColumns(Table table, IList<Comb> visibleDesignIds)
        {
            ArgumentValidation.CheckNull(nameof(table), table);

            HashSet<Comb> available = new HashSet<Comb>();
            foreach (TableColumn column in table.Controls)
            {
                if (IsIndividualizable(column))
                {
                    available.Add(column.DesignId);
                }
            }

            Dictionary<Comb, TableIndividualityColumn> existed = new Dictionary<Comb, TableIndividualityColumn>();
            foreach (TableIndividualityColumn column in Columns)
            {
                if (!existed.ContainsKey(column.DesignId))
                {
                    existed.Add(column.DesignId, column);
                }
            }

            TableIndividualityColumnCollection result = new TableIndividualityColumnCollection();
            HashSet<Comb> added = new HashSet<Comb>();

            // 已选列：只接受当前实际存在的列，未知或重复的标识直接忽略
            if (visibleDesignIds != null)
            {
                foreach (Comb designId in visibleDesignIds)
                {
                    if (!available.Contains(designId) || !added.Add(designId))
                    {
                        continue;
                    }

                    if (!existed.TryGetValue(designId, out TableIndividualityColumn column))
                    {
                        column = new TableIndividualityColumn() { DesignId = designId };
                    }
                    column.Visible = true;
                    result.Add(column);
                }
            }

            // 未选列：记为隐藏；已不存在的列记录不进入新集合，顺带清理
            foreach (TableColumn tableColumn in table.Controls)
            {
                if (!IsIndividualizable(tableColumn) || added.Contains(tableColumn.DesignId))
                {
                    continue;
                }

                if (!existed.TryGetValue(tableColumn.DesignId, out TableIndividualityColumn column))
                {
                    column = new TableIndividualityColumn() { DesignId = tableColumn.DesignId };
                }
                column.Visible = false;
                result.Add(column);
            }

            columns = result;
        }

        /// <summary>
        /// 钳制首尾冻结列数，避免隐藏列后左右冻结重叠或越界
        /// </summary>
        /// <param name="columnCount"></param>
        /// <param name="left"></param>
        /// <param name="right"></param>
        public static void ClampFrozenColCounts(int columnCount, ref int left, ref int right)
        {
            if (left < 0)
            {
                left = 0;
            }
            if (right < 0)
            {
                right = 0;
            }

            if (columnCount <= 0)
            {
                left = 0;
                right = 0;
                return;
            }

            if (left > columnCount)
            {
                left = columnCount;
            }
            if (left + right > columnCount)
            {
                right = columnCount - left;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="table"></param>
        /// <param name="tableIndividuality"></param>
        /// <returns></returns>
        public static bool TryGet(IRunningContext runningContext, Table table, out TableIndividuality tableIndividuality)
        {
            ArgumentValidation.CheckNull(nameof(table), table);
            return TryGet(runningContext, MetaUtil.BuildKey(table).ToString(), out tableIndividuality);
        }

        /// <summary>
        /// 按用户键读取个性化设置（DataKey.Empty 表示全局设置）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userKey"></param>
        /// <param name="target"></param>
        /// <param name="tableIndividuality"></param>
        /// <returns></returns>
        public static bool TryGet(IRunningContext runningContext, DataKey userKey, string target, out TableIndividuality tableIndividuality)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(target), target);
            return runningContext.Service<IIndividualityService>().TryGet<TableIndividuality>(runningContext, userKey, target, out tableIndividuality);
        }

        /// <summary>
        /// 读取全局个性化设置
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="table"></param>
        /// <param name="tableIndividuality"></param>
        /// <returns></returns>
        public static bool TryGetGlobal(IRunningContext runningContext, Table table, out TableIndividuality tableIndividuality)
        {
            ArgumentValidation.CheckNull(nameof(table), table);
            return TryGet(runningContext, DataKey.Empty, MetaUtil.BuildKey(table).ToString(), out tableIndividuality);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="target"></param>
        public static void Delete(IRunningContext runningContext, string target)
        {
            if (TryGet(runningContext, target, out TableIndividuality tableIndividuality))
            {
                tableIndividuality.Delete(runningContext);
            }
        }

        /// <summary>
        /// 按用户键删除个性化设置（DataKey.Empty 表示全局设置）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userKey"></param>
        /// <param name="target"></param>
        public static void Delete(IRunningContext runningContext, DataKey userKey, string target)
        {
            if (TryGet(runningContext, userKey, target, out TableIndividuality tableIndividuality))
            {
                tableIndividuality.Delete(runningContext);
            }
        }

        /// <summary>
        /// 复制当前个性化设置，并指定新的用户键
        /// </summary>
        /// <param name="userKey"></param>
        /// <returns></returns>
        public TableIndividuality CloneFor(DataKey userKey)
        {
            TableIndividuality clone = new TableIndividuality();
            clone.UserKey = userKey;
            clone.Target = Target;
            clone.FrozenLeftColCount = FrozenLeftColCount;
            clone.FrozenRightColCount = FrozenRightColCount;

            foreach (TableIndividualityColumn column in Columns)
            {
                clone.Columns.Add(new TableIndividualityColumn()
                {
                    DesignId = column.DesignId,
                    Width = column.Width,
                    Visible = column.Visible
                });
            }

            return clone;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModelKey"></param>
        /// <returns>目标表不存在或路径已变更时返回 null</returns>
        public static TableIndividuality GetOrCreate(IRunningContext runningContext, MetaModelKey metaModelKey)
        {
            Principal principal = Principal.Current;
            if (principal.Identity.UserKey.IsEmpty && !principal.Identity.IsAuthenticated)
            {
                return null;
            }

            return GetOrCreate(runningContext, metaModelKey, principal.Identity.UserKey);
        }

        /// <summary>
        /// 按用户键创建或获取个性化设置（DataKey.Empty 表示全局设置）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModelKey"></param>
        /// <param name="userKey"></param>
        /// <returns>目标表不存在或路径已变更时返回 null</returns>
        public static TableIndividuality GetOrCreate(IRunningContext runningContext, MetaModelKey metaModelKey, DataKey userKey)
        {
            string target = metaModelKey.ToString();

            TableIndividuality tableIndividuality;
            if (TryGet(runningContext, userKey, target, out tableIndividuality))
            {
                return tableIndividuality;
            }

            // 个人模式：没有个人记录时，以全局记录作为初始值
            if (!userKey.IsEmpty && TryGet(runningContext, DataKey.Empty, target, out TableIndividuality globalIndividuality))
            {
                return globalIndividuality.CloneFor(userKey);
            }

            Table table;
            try
            {
                table = MetaUtil.GetModelManager(runningContext.Kernel).Get(runningContext, metaModelKey) as Table;
            }
            catch
            {
                // 布局调整后表可能已被移除，或元模型路径已变更，忽略个性化配置
                return null;
            }

            if (table == null)
            {
                return null;
            }

            // 创建
            tableIndividuality = new TableIndividuality();
            tableIndividuality.UserKey = userKey;
            tableIndividuality.Target = target;
            tableIndividuality.FrozenLeftColCount = table.FrozenLeftColCount;
            tableIndividuality.FrozenRightColCount = table.FrozenRightColCount;

            HashSet<Comb> added = new HashSet<Comb>();
            foreach (TableColumn column in table.Controls)
            {
                if (!IsIndividualizable(column) || !added.Add(column.DesignId))
                {
                    continue;
                }

                TableIndividualityColumn tic = new TableIndividualityColumn();
                tic.DesignId = column.DesignId;
                tic.Width = 0;
                tic.Visible = true;
                tableIndividuality.Columns.Add(tic);
            }

            return tableIndividuality;
        }
    }
}
