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
using System.Runtime.InteropServices;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("2ad67403-d604-4be8-85f7-926713cc450d")] //0374d62a04d6e84b85f7926713cc450d
    public sealed class EntityTree
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Entity Parent { get; internal set; }

        /// <summary>
        /// 
        /// </summary>
        public string ParentSiciteName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntitySicite ParentSicite { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string TreecodeFieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityField TreecodeField { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string ChildCountFieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityField ChildCountField { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string LevelFieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityField LevelField
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int MaxLevel
        {
            get;
            set;
        } = Int32.MaxValue;

        /// <summary>
        /// 
        /// </summary>
        public int TreecodeSectionSize
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool Spread
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal bool GetSpread()
        {
            return Spread;
        }

        /// <summary>
        /// 扩展实体表的Id
        /// </summary>
        public Comb SpreadId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SpreadEntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSpreadEntityName()
        {
            if (string.IsNullOrEmpty(SpreadEntityName))
            {
                return $"{Parent.Name}{nameof(Spread)}";
            }
            return SpreadEntityName;
        }

        /// <summary>
        /// 筛选项
        /// </summary>
        public EntitySicite FilterSicite
        {
            get;
            private set;
        }

        /// <summary>
        /// 筛选项
        /// </summary>
        public string FilterSiciteName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityConfigurator"></param>
        internal void Initialize(IRunningContext runningContext, EntityConfigurator entityConfigurator)
        {
            ParentSicite = Parent.Sicites[ParentSiciteName];
            TreecodeField = Parent.Fields[TreecodeFieldName];
            ChildCountField = Parent.Fields[ChildCountFieldName];
            LevelField = Parent.Fields[LevelFieldName];
            if (!string.IsNullOrEmpty(FilterSiciteName))
            {
                FilterSicite = Parent.Sicites[FilterSiciteName];
            }
        }

        #region 生成或重算Treecode

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string BuildTreecodeFirstSection()
        {
            return new string(TextSequence.Char36.TemplateZero, TreecodeSectionSize);
        }

        /// <summary>
        /// 生成或重算Treecode
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="node"></param>
        public string GetNewTreecode(IDao dao, Edata node)
        {
            ICriteria criteria = dao.CreateCriteria(Parent.Name)
                .Add(ParentSicite.LocalIdField.BuildEq(node));
            if (FilterSicite != null)
            {
                // 加入筛选
                criteria.Add(FilterSicite.LocalIdField.BuildEq(node));
            }
            if (node.Status != DataStatus.New)
            {
                criteria.Add(VariableExpression.Ne(Parent.IdFieldName, node.Id));
            }

            List<Edata> siblings = criteria.AddOrder(Order.Desc(TreecodeField.Name))
                .SetFirstResult(0)
                .SetMaxResults(1)
                .List();

            if (siblings.Count == 1)
            {
                string previous = siblings[0].GetString(TreecodeField);
                return TextSequence.Char36.Next(previous);
            }

            string newSection = new string(TextSequence.Char36.TemplateZero, TreecodeSectionSize);
            DataKey parentKey = node.GetDataKey(ParentSicite);
            Edata parentNode;
            return !parentKey.IsEmpty && dao.TryLoad(parentKey, out parentNode)
                         ? string.Concat(parentNode.GetString(TreecodeField), newSection)
                         : newSection;
        }

        #endregion

        #region 排序子节点

        /// <summary>
        /// 排序子节点
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="parentId"></param>
        /// <param name="condition"></param>
        /// <param name="ordinals"></param>
        /// <returns></returns>
        public List<Edata> ReorderChildren(IDao dao, Comb parentId, Expression condition, int[] ordinals)
        {
            ArgumentValidation.CheckNull(nameof(dao), dao);
            ArgumentValidation.CheckNull(nameof(ordinals), ordinals);

            string parentTreecode = parentId == Comb.Empty ? string.Empty : dao.Load(Parent.Name, parentId).GetString(TreecodeFieldName);

            List<Edata> descendants = dao.CreateCriteria(Parent.Name)
                .Add(new LikeExpression(TreecodeField.ToExpression(), LikeMatchMode.Start, parentTreecode))
                .Add(condition, true)
                .AddOrder(Order.Asc(TreecodeFieldName))
                .List();

            EdataForest forest = new EdataForest(Parent, descendants);
            List<Edata> children = forest.Tree.Children.GetDataList();

            CUtil.Reorder(children, ordinals);
            string childTreecode = string.Concat(parentTreecode, new string(TextSequence.Char36.TemplateZero, TreecodeSectionSize));
            foreach(Edata child in children)
            {
                child[TreecodeFieldName] = childTreecode;
                EdataTree tree = forest.Get(child.Id);
                foreach(EdataTree node in tree)
                {
                    Tree<Edata> parentNode = node.Parent;
                    if(node == tree || parentNode == null)
                    {
                        // 跳过子树根节点
                        continue;
                    }

                    string localTreecode = node.Value.GetString(TreecodeFieldName)[^TreecodeSectionSize..];
                    node.Value[TreecodeFieldName] = parentNode.Value[TreecodeFieldName] + localTreecode;
                }
                childTreecode = TextSequence.Char36.Next(childTreecode);
            }

            return forest.ToAllEdata();
        }

        #endregion

        #region 计算展开

        /// <summary>
        /// 新增后重算展开数据
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="data"></param>
        public void ProcessSpreadsWhenAdded(IDao dao, Edata data)
        {
            List<Edata> ancestories = dao.CreateTree(Parent.Name).GetAncestories(data, false);
            ancestories.Add(data);
            EdataTable spreads = new EdataTable(dao.EntityConfigurator.Get(GetSpreadEntityName()));
            foreach (Edata ancestory in ancestories)
            {
                Edata spread = new Edata(spreads.Entity);
                spread[SPREAD_FIELD_CURRENT_ID] = ancestory.Id;
                spread[SPREAD_FIELD_DESCENDANT_ID] = data.Id;
                spreads.Add(spread);
            }
            dao.Insert(spreads);
        }

        /// <summary>
        /// 删除前重算展开数据
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="data"></param>
        public void ProcessSpreadsWhenDeleting(IDao dao, Edata data)
        {
            Entity spreadEntity = dao.EntityConfigurator.Get(GetSpreadEntityName());
            Expression condition = Expression.Or(spreadEntity.Fields[SPREAD_FIELD_CURRENT_ID].BuildEq(data.Id),
                                                 spreadEntity.Fields[SPREAD_FIELD_DESCENDANT_ID].BuildEq(data.Id));
            dao.Delete(dao.CreateCriteria(GetSpreadEntityName()).Add(condition));
        }

        /// <summary>
        /// 重算展开（全部）
        /// </summary>
        /// <param name="dao"></param>
        public void RecalculateSpread(IDao dao)
        {
            if (!Spread)
            {
                return;
            }

            EdataForest forest = dao.CreateTree(Parent.Name).Forest();
            EdataTable spreads = new EdataTable(dao.EntityConfigurator.Get(GetSpreadEntityName()));
            // 已处理数据，避免异常数据导致死循环
            HashSet<Comb> processed = new HashSet<Comb>();
            foreach(EdataTree tree in forest.Trees)
            {
                RecursiveCalculateSpread(dao, tree, spreads, processed);
            }

            dao.ClearUp(spreads.EntityName);
            dao.Insert(spreads);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="current"></param>
        /// <param name="spreads"></param>
        /// <param name="processed"></param>
        private static void RecursiveCalculateSpread(IDao dao, EdataTree current, EdataTable spreads, HashSet<Comb> processed)
        {
            foreach(EdataTree data in current)
            {
                Edata spread = new Edata(spreads.Entity);
                spread[SPREAD_FIELD_CURRENT_ID] =current.Value.Id;
                spread[SPREAD_FIELD_DESCENDANT_ID] = data.Value.Id;
                spreads.Add(spread);
            }

            if (processed.Contains(current.Value.Id))
            {
                throw new EaException($"数据异常，处理数据{current.Value.DataKey}时检测到无限循环。");
            }
            processed.Add(current.Value.Id);

            foreach(EdataTree child in current.Children)
            {
                RecursiveCalculateSpread(dao, child, spreads, processed);
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void OnSetting(IRunningContext runningContext)
        {
            if (Spread)
            {
                // 确保为关系扩展表生成Id
                if (SpreadId.IsEmpty)
                {
                    SpreadId = Comb.NewComb();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Entity CreateSpread()
        {
            Entity entity = new Entity(true);
            entity.Id = SpreadId;
            entity.Name = GetSpreadEntityName();
            entity.Sn = EntityConfigurator.GetTreeSpreadSn(Parent.Sn);
            entity.Type = EntityType.Table;

            entity.Fields.Add(EntityField.Create(SPREAD_FIELD_CURRENT_ID, CombType.Default));
            entity.Fields.Add(EntityField.Create(SPREAD_FIELD_DESCENDANT_ID, CombType.Default));
            entity.Sicites.Add(EntitySicite.Create(SPREAD_SICITE_CURRENT, Parent.Name, SPREAD_FIELD_CURRENT_ID, true));
            entity.Sicites.Add(EntitySicite.Create(SPREAD_SICITE_DESCENDANT, Parent.Name, SPREAD_FIELD_DESCENDANT_ID, true));
            if (FilterSicite != null)
            {
                entity.Fields.Add(EntityField.Create(SPREAD_FIELD_FILTER_ID, CombType.Default));
                entity.Sicites.Add(EntitySicite.Create(SPREAD_SICITE_FILTER, FilterSicite.TargetEntityName, SPREAD_FIELD_FILTER_ID, true));
            }

            return entity;
        }

        /// <summary>
        /// 
        /// </summary>
        public const string SPREAD_SICITE_FILTER = "Filter";
        /// <summary>
        /// 
        /// </summary>
        public const string SPREAD_SICITE_CURRENT = "Current";
        /// <summary>
        /// 
        /// </summary>
        public const string SPREAD_SICITE_DESCENDANT = "Descendant";
        /// <summary>
        /// 
        /// </summary>
        public const string SPREAD_FIELD_FILTER_ID = "FilterId";
        /// <summary>
        /// 
        /// </summary>
        public const string SPREAD_FIELD_CURRENT_ID = "CurrentId";
        /// <summary>
        /// 
        /// </summary>
        public const string SPREAD_FIELD_DESCENDANT_ID = "DescendantId";

    }
}
