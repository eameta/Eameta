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
    /// 树形数据子节点数偏移任务
    /// </summary>
    public sealed class TreeChildCountOffsetDaoTask : IDaoTask
    {
        private readonly DataKey dataKey;
        private readonly string key;
        private int offset;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        public TreeChildCountOffsetDaoTask(DataKey dataKey)
        {
            ArgumentValidation.CheckEmpty("dataKey", dataKey);
            this.dataKey = dataKey;
            key = dataKey.ToString();
        }

        /// <summary>
        /// 任务标识
        /// </summary>
        public string Key
        {
            get { return key; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public void Offset(int value)
        {
            offset += value;
        }

        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="dao"></param>
        public void Execute(IDao dao)
        {
            if (offset == 0)
            {
                return;
            }

            Edata data;
            if (!dao.TryLoad(dataKey, out data))
            {
                return;
            }

            EntityTree entityTree = data.Entity.Tree;
            data[entityTree.ChildCountFieldName] = data.GetInt32(entityTree.ChildCountFieldName) + offset;
            dao.Save(data);
        }
    }
}
