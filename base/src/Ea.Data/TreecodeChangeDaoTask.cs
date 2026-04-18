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
using Ea.Data.Expressive;
using Ea.Expressive;

namespace Ea.Data
{
    /// <summary>
    /// 树形数据树形编码修改任务
    /// </summary>
    public sealed class TreecodeChangeDaoTask: IDaoTask
    {
        private readonly Edata data;
        private readonly string key;
        private string previousTreecode;
        private string currentTreecode;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        public TreecodeChangeDaoTask(Edata data)
        {
            this.data = data;
            key = data.DataKey.ToString();
            previousTreecode = data.GetOriginal().GetString(data.Entity.Tree.TreecodeFieldName);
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
        public string PreviousTreecode
        {
            get { return previousTreecode; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string CurrentTreecode
        {
            get { return currentTreecode; }
            set { currentTreecode = value; }
        }

        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="dao"></param>
        public void Execute(IDao dao)
        {
            Entity entity = data.Entity;
            EntityTree entityTree = entity.Tree;

            // 无子节点时，不需要处理下级节点的Treecode重算
            if (data.GetInt32(entityTree.ChildCountFieldName) == 0)
            {
                return;
            }

            foreach (Edata child in dao.CreateCriteria(entity.Name)
                .Add(VariableExpression.Eq(entityTree.ParentSicite.LocalIdFieldName, data.Id))
                .List())
            {
                string treecode = child.GetString(entityTree.TreecodeFieldName);
                treecode = CurrentTreecode + treecode.Substring(PreviousTreecode.Length);
                child[entityTree.TreecodeFieldName] = treecode;
                if (entityTree.LevelField != null)
                {
                    child[entityTree.LevelField] = treecode.Length / entityTree.TreecodeSectionSize;
                }
                dao.Save(child);
            }
        }
    }
}
