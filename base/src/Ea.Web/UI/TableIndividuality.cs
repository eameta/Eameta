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
        public bool FrozenFootEnable
        {
            get;
            set;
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
            return TryGet(runningContext, MetaUtil.BuildKey(table).ToString(), out tableIndividuality);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModelKey"></param>
        /// <returns></returns>
        public static TableIndividuality GetOrCreate(IRunningContext runningContext, MetaModelKey metaModelKey)
        {
            string target = metaModelKey.ToString();

            TableIndividuality tableIndividuality;
            if (TryGet(runningContext, target, out tableIndividuality))
            {
                return tableIndividuality;
            }

            // 创建
            Table table = (Table)MetaUtil.GetModelManager(runningContext.Kernel).Get(runningContext, metaModelKey);
            tableIndividuality = new TableIndividuality();
            tableIndividuality.UserKey = Principal.Current.Identity.UserKey;
            tableIndividuality.Target = metaModelKey.ToString();
            tableIndividuality.FrozenLeftColCount = table.FrozenLeftColCount;
            tableIndividuality.FrozenRightColCount = table.FrozenRightColCount;
            foreach(TableColumn column in table.Controls)
            {
                if (column.DesignIdIsAssigned)
                {
                    TableIndividualityColumn tic = new TableIndividualityColumn();
                    tic.DesignId = column.DesignId;
                    tic.Width = 0;
                    tableIndividuality.Columns.Add(tic);
                }
            }

            return tableIndividuality;
        }
    }
}
