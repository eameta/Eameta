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

using Ea.Authentication;
using Ea.Data.Expressive;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Logging;
using Ea.Xml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Source
{
    /// <summary>
    /// 表分组组装数据源
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("d9318903-91d7-4715-91d6-7e90372ab7b7")] //038931d9d791154791d67e90372ab7b7
    public sealed class EdataGroupBuildSource : DataSource
    {
        /// <summary>
        /// 
        /// </summary>
        public override bool IsMultiple
        {
            get;
            set;
        } = true;

        #region 分组相关属性

        /// <summary>
        /// 分组数据源前缀
        /// </summary>
        public string GroupSourcePrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 分组关系前缀
        /// </summary>
        public string GroupJoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public JoinSequence GroupJoinSequence
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string GroupEntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity GroupBentity
        {
            get;
            private set;
        }

        /// <summary>
        /// 分组筛选条件
        /// </summary>
        public Expression GroupFilterCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 分组视图主表筛选条件
        /// </summary>
        public Expression GroupPrimaryCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 分组排序条件
        /// </summary>
        public OrderCollection GroupOrders
        {
            get;
            set;
        }

        #endregion

        #region 项相关属性

        /// <summary>
        /// 项数据源前缀
        /// </summary>
        public string ItemSourcePrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 项关系前缀
        /// </summary>
        public string ItemJoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public JoinSequence ItemJoinSequence
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string ItemEntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity ItemBentity
        {
            get;
            private set;
        }

        /// <summary>
        /// 项筛选条件
        /// </summary>
        public Expression ItemFilterCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 项视图主表筛选条件
        /// </summary>
        public Expression ItemPrimaryCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 项排序条件
        /// </summary>
        public OrderCollection ItemOrders
        {
            get;
            set;
        }

        #endregion

        /// <summary>
        /// 分隔符
        /// </summary>
        [XmlIgnoreValue("")]
        public string Separator
        {
            get;
            set;
        }

        /// <summary>
        /// 组装表达式
        /// </summary>
        public Expression BuildExpression
        {
            get;
            set;
        }

        /// <summary>
        /// 组装用表达式资源（用于组装表达式）
        /// </summary>
        [XmlIgnore]
        public ExpressionResource BuildExpressionResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 分组（可以是查询量，也可以是查询项时的变量）
        /// </summary>
        [XmlIgnore]
        public DataItemResource Group
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public ExpressionResource GroupExpressionResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 项（可以是查询量，也可以是组装时的变量）
        /// </summary>
        [XmlIgnore]
        public DataItemResource Item
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public ExpressionResource ItemExpressionResource
        {
            get;
            private set;
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            // 分组
            if (String.IsNullOrEmpty(GroupSourcePrefix))
            {
                // 直接数据表查询方式
                GroupBentity = runningContext.Service<IBentityService>().Get(GroupEntityName);
            }
            else
            {
                // 已有数据源
                // 找到起始数据表，并根据关联关系找到目的表
                ExpressionResource parentExpressionResource = Parent.ExpressionResource;
                GroupBentity = parentExpressionResource.GetBySourcePrefix(GroupSourcePrefix).GetSpec<Bentity>();
                if (!String.IsNullOrEmpty(GroupJoinPrefix))
                {
                    GroupJoinSequence = JoinSequence.Parse(runningContext.Service<IEntityService>().Configurator, GroupBentity.EntityName, GroupJoinPrefix);
                    GroupBentity = runningContext.Service<IBentityService>().Get(GroupJoinSequence.EndEntity.Name);
                }
            }

            Group = DataItemResource.Create<Edata>(false, Parent.DataResourceOwnerId, $"{Id}_{nameof(Group)}", string.Empty)
                .AddSpecs(GroupBentity.ToSpecs())
                .AddDisplayName(rc => rc.Kernel.Resource.GetPropertyString(typeof(EdataGroupBuildSource), nameof(Group)));
            GroupExpressionResource = new(Parent.ExpressionResource);
            GroupExpressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, new string[] { nameof(Group) }, null));

            // 组内项
            if (String.IsNullOrEmpty(ItemSourcePrefix))
            {
                // 直接数据表查询方式
                ItemBentity = runningContext.Service<IBentityService>().Get(ItemEntityName);
            }
            else
            {
                // 已有数据源
                // 找到起始数据表，并根据关联关系找到目的表
                ItemBentity = GroupExpressionResource.GetBySourcePrefix(ItemSourcePrefix).GetSpec<Bentity>();
                if (!String.IsNullOrEmpty(ItemJoinPrefix))
                {
                    ItemJoinSequence = JoinSequence.Parse(runningContext.Service<IEntityService>().Configurator, ItemBentity.EntityName, ItemJoinPrefix);
                    ItemBentity = runningContext.Service<IBentityService>().Get(ItemJoinSequence.EndEntity.Name);
                }
            }

            Item = DataItemResource.Create<Edata>(false, Parent.DataResourceOwnerId, $"{Id}_{nameof(Item)}", string.Empty)
                .AddSpecs(ItemBentity.ToSpecs())
                .AddDisplayName(rc => rc.Kernel.Resource.GetPropertyString(typeof(EdataGroupBuildSource), nameof(Item)));
            ItemExpressionResource = new(GroupExpressionResource);
            ItemExpressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, new string[] { nameof(Item) }, null));

            // 组装
            BuildExpressionResource = new(Parent.ExpressionResource);
            BuildExpressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, new string[] { nameof(Item) }, null));

            // 对外提供
            DataItemResource = DataItemResource.Create<string>(false, Parent.DataResourceOwnerId, Id.ToString())
                .AddDisplayName(ModelComment);
            ParameterDataItemResources.Add(DataItemResource);
            if (IsMultiple)
            {
                // 上一条
                Previous = DataItemResource.Create<string>(false, Parent.DataResourceOwnerId, $"{Id}_{nameof(Previous)}")
                    .AddDisplayName(new FormatMultilingualText(UsualTextTemplate.BracketPrevious0, new PlainMultilingualText(ModelComment)));
                ParameterDataItemResources.Add(Previous);
                // 下一条
                Next = DataItemResource.Create<string>(false, Parent.DataResourceOwnerId, $"{Id}_{nameof(Next)}")
                    .AddDisplayName(new FormatMultilingualText(UsualTextTemplate.BracketNext0, new PlainMultilingualText(ModelComment)));
                ParameterDataItemResources.Add(Next);
            }
        }

        #endregion

        #region 获取数据

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override ICollection GetMultipleData(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            List<List<Edata>> groupsItems = new();
            foreach (Edata group in GetAllGroupData(runningContext, expressionContext))
            {
                groupsItems.Add(new List<Edata>(GetAllItemData(runningContext, expressionContext, group)));
            }

            List<List<Edata>> crosses = new();
            if (groupsItems.Count > 0)
            {
                Edata[] buffer = new Edata[groupsItems.Count];
                ToCross(crosses, groupsItems, groupsItems.Count, 0, buffer);
            }

            List<string> results = new();
            foreach(List<Edata> crossOne in crosses)
            {
                results.Add(BuildOne(runningContext, expressionContext, crossOne));
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="dataList"></param>
        /// <returns></returns>
        private string BuildOne(IRunningContext runningContext, ExpressionContext expressionContext, List<Edata> dataList)
        {
            List<string> parts = new(dataList.Count);
            ExpressionContext oneExpressionContext = new ExpressionContext(expressionContext, BuildExpressionResource);
            foreach (Edata one in dataList)
            {
                oneExpressionContext.VariableSources.Set(Item.GlobalName, one);
                parts.Add(BuildExpression.Evaluate<string>(runningContext, oneExpressionContext));
            }
            return string.Join(Separator ?? string.Empty, parts);
        }

        /// <summary>
        /// 将分组项数据转换为叉乘数据
        /// </summary>
        /// <param name="crosses"></param>
        /// <param name="groupsItems"></param>
        /// <param name="groupCount"></param>
        /// <param name="groupIndex"></param>
        /// <param name="buffer"></param>
        private static void ToCross(List<List<Edata>> crosses, List<List<Edata>> groupsItems, int groupCount, int groupIndex, Edata[] buffer)
        {
            List<Edata> groupItems = groupsItems[groupIndex];
            
            if ((groupIndex + 1) < groupCount)
            {
                // 继续下一组
                foreach(Edata groupItem in  groupItems)
                {
                    buffer[groupIndex] = groupItem;
                    ToCross(crosses, groupsItems, groupCount, groupIndex + 1, buffer);
                }
                return;
            }

            // 最后一组
            foreach (Edata groupItem in groupItems)
            {
                buffer[groupIndex] = groupItem;
                crosses.Add(new List<Edata>(buffer));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        protected override object GetSingleData(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            ICollection c = GetMultipleData(runningContext, expressionContext);
            return c.Count > 0 ? CUtil.First<object>(c) : null;
        }

        #endregion

        #region 获取分组数据

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private ICollection<Edata> GetAllGroupData(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return string.IsNullOrEmpty(GroupSourcePrefix)
                         ? GetGroupDirects(runningContext, expressionContext)
                         : GetGroupJoinings(runningContext, expressionContext);
        }

        /// <summary>
        /// 关联定位方式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private ICollection<Edata> GetGroupJoinings(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            Edata sourceStart = expressionContext.VariableSources.Get<Edata>(runningContext, GroupSourcePrefix);

            ICollection<Edata> results;
            if (String.IsNullOrEmpty(GroupJoinPrefix))
            {
                results = new List<Edata>();
                results.Add(sourceStart);
            }
            else
            {
                results = new DataIslandInquiry(runningContext).GetJoinings(runningContext, sourceStart.DataKey, GroupJoinSequence);
            }

            // 去掉已删除数据
            results = CUtil.Filter(results, result => result.Status != DataStatus.Deleting);

            // 采用筛选条件来筛选
            List<Edata> filtered = new List<Edata>(results.Count);
            if (GroupFilterCondition == null)
            {
                // 筛选条件为空的情况
                filtered.AddRange(results);
            }
            else
            {
                foreach (Edata data in results)
                {
                    ExpressionContext oneExpressionContext = new(expressionContext, GroupExpressionResource);
                    if (GroupFilterCondition.Evaluate<bool>(runningContext, oneExpressionContext))
                    {
                        filtered.Add(data);
                    }
                }
            }

            // 排序
            if (GroupOrders != null && GroupOrders.Count > 0)
            {
                filtered.Sort(new EdataSorte(runningContext, GroupBentity.Entity, GroupOrders).Compare);
            }

            return filtered;
        }

        /// <summary>
        /// 直接查询方式（不通过数据岛）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private List<Edata> GetGroupDirects(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            ExpressionResource expressionResource = new (GroupExpressionResource);
            expressionResource.Queriables.Set(Group.GlobalName);
            expressionContext = new ExpressionContext(expressionContext, expressionResource);

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(expressionContext, true);
            if (GroupOrders != null)
            {
                criteria.AddOrder(GroupOrders);
            }
            criteria.Add(GroupFilterCondition, true);
            return criteria.List();
        }

        #endregion

        #region 获取每组的项数据

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="group"></param>
        /// <returns></returns>
        private ICollection<Edata> GetAllItemData(IRunningContext runningContext, ExpressionContext expressionContext, Edata group)
        {
            expressionContext = new(expressionContext, ItemExpressionResource);
            expressionContext.VariableSources.Set(Group.GlobalName, group);

            return string.IsNullOrEmpty(ItemSourcePrefix)
                         ? GetItemDirects(runningContext, expressionContext)
                         : GetItemJoinings(runningContext, expressionContext);
        }

        /// <summary>
        /// 关联定位方式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private ICollection<Edata> GetItemJoinings(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            Edata sourceStart = expressionContext.VariableSources.Get<Edata>(runningContext, ItemSourcePrefix);

            ICollection<Edata> results;
            if (String.IsNullOrEmpty(ItemJoinPrefix))
            {
                results = new List<Edata>();
                results.Add(sourceStart);
            }
            else
            {
                results = new DataIslandInquiry(runningContext).GetJoinings(runningContext, sourceStart.DataKey, ItemJoinSequence);
            }

            // 去掉已删除数据
            results = CUtil.Filter(results, result => result.Status != DataStatus.Deleting);

            // 采用筛选条件来筛选
            List<Edata> filtered = new List<Edata>();
            if (ItemFilterCondition == null)
            {
                // 筛选条件为空的情况
                filtered.AddRange(results);
            }
            else
            {
                foreach (Edata data in results)
                {
                    if (ItemFilterCondition.Evaluate<bool>(runningContext, expressionContext))
                    {
                        filtered.Add(data);
                    }
                }
            }

            // 排序
            if (ItemOrders != null && ItemOrders.Count > 0)
            {
                filtered.Sort(new EdataSorte(runningContext, ItemBentity.Entity, ItemOrders).Compare);
            }

            return filtered;
        }

        /// <summary>
        /// 直接查询方式（不通过数据岛）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private List<Edata> GetItemDirects(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            ExpressionResource expressionResource = new ExpressionResource(ItemExpressionResource);
            expressionResource.Queriables.Set(Item.GlobalName);

            expressionContext = new ExpressionContext(expressionContext, expressionResource);

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(expressionContext, true);
            if (ItemOrders != null)
            {
                criteria.AddOrder(ItemOrders);
            }
            criteria.Add(ItemFilterCondition, true);
            return criteria.List();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="groupBentity"></param>
        /// <returns></returns>
        public static VariableExpressionResourceProvider CreateGroupQueryExpressionResourceProvider(IRunningContext runningContext, Comb id, Bentity groupBentity)
        {
            return new VariableExpressionResourceProvider(id, nameof(Group), groupBentity, string.Empty) { DisplayName = "分组表" };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="ownerId"></param>
        /// <param name="groupBentity"></param>
        /// <param name="expressionResource"></param>
        public static void PrepareGroupQuery(IRunningContext runningContext, Comb ownerId, Bentity groupBentity, ExpressionResource expressionResource)
        {
            VariableExpressionResourceProvider verp = CreateGroupQueryExpressionResourceProvider(runningContext, ownerId, groupBentity);
            expressionResource.Providers.Add(verp);
            expressionResource.Queriables.Set(verp.VariableSourceGlobalName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="ownerId"></param>
        /// <param name="groupBentity"></param>
        /// <param name="itemBentity"></param>
        /// <param name="expressionResource"></param>
        public static void PrepareItemQuery(IRunningContext runningContext, Comb ownerId, Bentity groupBentity, Bentity itemBentity, ExpressionResource expressionResource)
        {
            expressionResource.Providers.Add(CreateGroupQueryExpressionResourceProvider(runningContext, ownerId, groupBentity));
            VariableExpressionResourceProvider verp = new(ownerId, nameof(Item), itemBentity, string.Empty) { DisplayName = "组内项表" };
            expressionResource.Providers.Add(verp);
            expressionResource.Queriables.Set(verp.VariableSourceGlobalName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="ownerId"></param>
        /// <param name="itemBentity"></param>
        /// <param name="expressionResource"></param>
        public static void PrepareBuild(IRunningContext runningContext, Comb ownerId, Bentity itemBentity, ExpressionResource expressionResource)
        {
            VariableExpressionResourceProvider verp = new(ownerId, nameof(Item), itemBentity, string.Empty) { DisplayName = "组内项表" };
            expressionResource.Providers.Add(verp);
        }
    }
}
