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

using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Text;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Validating
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("47078403-c9e6-4ac9-b086-bf69e866a9be")] //03840747e6c9c94ab086bf69e866a9be
    public class BentityValidation : PrimaryMetaModelWithDisplayNameCombIdentified, IBentityValidation, IMetaModelEasyExpressionResource
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = @"Data\Validating";

        private ExpressionResource expressionResource;
        private DataItemResource current;
        private DataItemResource original;
        private DataItemResourceMap dataItemResources;

        private TextBuilding messageBuilding;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public DataItemResource Current
        {
            get => current;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public DataItemResource Original
        {
            get => original;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public TextBuilding MessageBuilding
        {
            get => messageBuilding ?? SetMessageBuilding(new TextBuilding());
            set => SetMessageBuilding(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private TextBuilding SetMessageBuilding(TextBuilding value)
        {
            messageBuilding = value;
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(MessageBuilding);
            }
            return messageBuilding;
        }

        /// <summary>
        /// 启用
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool Enable
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 先决条件
        /// </summary>
        public Expression Precondition
        {
            get;
            set;
        }

        /// <summary>
        /// 验证表达式
        /// </summary>
        public Expression ValidatingExpression
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityValidatingSceneCollection Scenes
        {
            get;
        } = new BentityValidatingSceneCollection();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public string GetMessage(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (messageBuilding != null && !messageBuilding.IsEmpty)
            {
                return messageBuilding.Build(runningContext, expressionContext);
            }
            return DisplayName.Get(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        bool IBentityValidation.IsUpdated(IRunningContext runningContext, Edata data)
        {
            return DependentFieldBits.EnsureRoot().Bits.IsAnyAnd(data.GetUpdatedFields());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        bool IBentityValidation.Validate(IRunningContext runningContext, ExpressionContext expressionContext, bool silence)
        {
            if (!IsMatch(runningContext, expressionContext))
            {
                return false;
            }

            if (Expression.IsNullOrEmpty(ValidatingExpression) || ValidatingExpression.Evaluate<bool>(runningContext, expressionContext))
            {
                // 符合验证条件
                return true;
            }

            if (silence)
            {
                return false;
            }
            string message = GetMessage(runningContext, expressionContext);
            Edata data = expressionContext.VariableSources.Get<Edata>(runningContext, current.GlobalName);
            throw BentityValidatingException.Create(runningContext, message, data.DataKey, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private bool IsMatch(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return Enable && (Expression.IsNullOrEmpty(Precondition) || Precondition.Evaluate<bool>(runningContext, expressionContext));
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity Bentity
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            Bentity = runningContext.Service<IBentityService>().Get(EntityName);

            expressionResource = new ExpressionResource(base.ExpressionResource);
            current = DataItemResource.Create<Edata>(false, Id, string.Empty, string.Empty)
                .AddDisplayName(new HandlerMultilingualText(rc => rc.Kernel.Resource.GetPropertyString(typeof(BentityValidation), nameof(Current))))
                .AddSpecs(Bentity.ToSpecs());
            original = DataItemResource.Create<Edata>(false, Id, nameof(Original), nameof(Original))
                .AddDisplayName(new HandlerMultilingualText( rc => rc.Kernel.Resource.GetPropertyString(typeof(BentityValidation), nameof(Original))))
                .AddSpecs(Bentity.ToSpecs());
            dataItemResources = new()
                {
                    current,
                    original
                };
            expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext));
            expressionResource.ToReadOnly();

            // 计算依赖字段
            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            JoinFieldBits dependentFieldBits = new JoinFieldBits(Bentity.Entity);
            if (!Expression.IsNullOrEmpty(Precondition))
            {
                dependentFieldBits.Merge(EntityVariable.GetFieldBits(entityConfigurator, ExpressionResource, Current.GlobalName, Precondition));
                dependentFieldBits.Merge(EntityVariable.GetFieldBits(entityConfigurator, ExpressionResource, Original.GlobalName, Precondition));
            }
            if (!Expression.IsNullOrEmpty(ValidatingExpression))
            {
                dependentFieldBits.Merge(EntityVariable.GetFieldBits(entityConfigurator, ExpressionResource, Current.GlobalName, ValidatingExpression));
                dependentFieldBits.Merge(EntityVariable.GetFieldBits(entityConfigurator, ExpressionResource, Original.GlobalName, ValidatingExpression));
            }
            DependentFieldBits = dependentFieldBits;

            if (MessageBuilding != null && !MessageBuilding.IsEmpty)
            {
                MessageBuilding.Initialize(runningContext);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => expressionResource;

        /// <summary>
        /// 
        /// </summary>
        public JoinFieldBits DependentFieldBits
        {
            get;
            private set;
        }

        #region IMetaModelEasyExpressionResource 成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="aliasOrGlobalName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        bool IMetaModelEasyExpressionResource.TryGetDataItemResource(string aliasOrGlobalName, out DataItemResource value)
        {
            return dataItemResources.TryGetValue(aliasOrGlobalName, out value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<DataItemResource> IMetaModelEasyExpressionResource.GetDataItemResourceEnumerator()
        {
            return dataItemResources.GetEnumerator();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, EntityName, Id.ToString());
        }

        /// <summary>
        /// 创建排序器（不要保存排序器，用完即丢弃）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static IComparer<BentityValidation> CreateComparer(IRunningContext runningContext)
        {
            return new Comparer(runningContext);
        }

        #region 数据验证排序器

        /// <summary>
        /// 
        /// </summary>
        private sealed class Comparer : IComparer<BentityValidation>
        {
            private readonly IRunningContext runningContext;

            public Comparer(IRunningContext runningContext)
            {
                this.runningContext = runningContext;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="item1"></param>
            /// <param name="item2"></param>
            /// <returns></returns>
            public int Compare(BentityValidation item1, BentityValidation item2)
            {
                int result = String.Compare(item1.Bentity.DisplayName.Get(runningContext), item2.Bentity.DisplayName.Get(runningContext));
                if (result != 0)
                {
                    return result;
                }
                return String.Compare(item1.DisplayName.Get(runningContext), item2.DisplayName.Get(runningContext));
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="dataStatus"></param>
        /// <param name="moment"></param>
        /// <returns></returns>
        public static ICollection<BentityValidation> GetAll(IRunningContext runningContext, string entityName, DataStatus dataStatus, BentityValidatingMoment moment)
        {
            List<BentityValidation> bvs = new List<BentityValidation>();
            foreach(BentityValidation bv in runningContext.Service<IBentityValidationService>().GetValidationsByEntity(entityName))
            {
                if (bv.Scenes.IsMatch(dataStatus, moment))
                {
                    bvs.Add(bv);
                }
            }
            return bvs;
        }
    }
}
