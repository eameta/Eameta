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
using Ea.Data.Caching;
using Ea.Data.Expressive;
using Ea.Expressive;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 层次型数据查询接口实现类
    /// </summary>
    internal sealed class TreeQueryImpl : ITreeQuery
    {
        private readonly DaoImpl dao;
        private readonly string entityName;
        private readonly Entity entity;
        private readonly int entitySn;
        private readonly EntityTree entityTree;

        /// <summary>
        /// 层次型数据查询接口实现类
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="entityName"></param>
        internal TreeQueryImpl(DaoImpl dao, string entityName)
        {
#if DEBUG
            Debug.AssertIsNotNull(dao);
            Debug.AssertIsNotNull(entityName);
#endif

            this.dao = dao;
            this.entityName = entityName;
            entity = dao.EntityConfigurator.Get(entityName);
            entitySn = entity.Sn;
            entityTree = entity.Tree;
        }

        /// <summary>
        /// 获取整颗树
        /// </summary>
        /// <returns></returns>
        public EdataForest Forest()
        {
            Order order = Order.Asc(entityTree.TreecodeField.Name);

            ICriteria criteria = dao.CreateCriteria(entityName, true);
            if (!criteria.ContainsOrder(order.Expression))
            {
                criteria.AddOrder(order);
            }

            List<Edata> list = criteria.List();
            return new EdataForest(entity, list);
        }

        /// <summary>
        /// 获取当前数据的所有上级数据
        /// </summary>
        /// <param name="current"></param>
        /// <param name="includeLob"></param>
        /// <returns></returns>
        public List<Edata> GetAncestories(Edata current, bool includeLob)
        {
            ArgumentValidation.CheckNull(nameof(current), current);

            string treecode = current.GetString(entityTree.TreecodeField);
            if (treecode.Length <= entityTree.TreecodeSectionSize)
            {
                // 根节点无上级
                return new List<Edata>();
            }

            Expression condition = null;
            string ancestoryTreecode = treecode;
            do
            {
                ancestoryTreecode = ancestoryTreecode.Substring(0, ancestoryTreecode.Length - entityTree.TreecodeSectionSize);
                if (ancestoryTreecode.Length >= entityTree.TreecodeSectionSize)
                {
                    condition = Expression.Or(condition, entityTree.TreecodeField.BuildEq(ancestoryTreecode));
                }
            } while (ancestoryTreecode.Length > entityTree.TreecodeSectionSize);

            return dao.CreateCriteria(entityName, includeLob)
                .Add(condition)
                .AddOrder(Order.Asc(entityTree.TreecodeField.Name))
                .List();
        }
    }
}