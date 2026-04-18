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
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("63218403-c55f-4eea-a21c-799545a57c7f")] //038421635fc5ea4ea21c799545a57c7f
    public sealed class PredefinedFilling : PrimaryMetaModelWithCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = @"Data\Predefined";

        private DataResourceDeclaration sourceDeclaration;
        private PredefinedBentityFilling filling;

        /// <summary>
        /// 
        /// </summary>
        public string TargetEntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity TargetBentity
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string TargetSourcePrefix
        {
            get;
            private set;
        }

        /// <summary>
        /// 数据资源声明，这里有要确保装填目标加入到声明中
        /// </summary>
        public DataResourceDeclaration SourceDeclaration
        {
            get { return sourceDeclaration ??= InitializeSourceDeclaration(new DataResourceDeclaration()); }
            set { sourceDeclaration = InitializeSourceDeclaration(value); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="drd"></param>
        /// <returns></returns>
        private DataResourceDeclaration InitializeSourceDeclaration(DataResourceDeclaration drd)
        {
            if (drd == null)
            {
                return drd;
            }

            drd.PropertyName = nameof(SourceDeclaration);
            if (drd.OwnerId.IsEmpty)
            {
                drd.OwnerId = Id;
            }
            drd.SetParentMetaModel(this);
            drd.MultiEnable = false;
            return drd;
        }

        /// <summary>
        /// 
        /// </summary>
        public PredefinedBentityFilling Filling
        {
            get { return filling ??= new PredefinedBentityFilling() { Parent = this}; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                filling = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return ModelComment ?? base.InnerGetDesigningDisplayName(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, TargetEntityName, Id.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            TargetBentity = runningContext.Service<IBentityService>().Get(TargetEntityName);
            // 确保装填目标加入到声明
            DataItemResourceDeclaration dird;
            if (!SourceDeclaration.Items.TryGet(typeof(Edata), BentityFilling.TARGET_ITEM_KEY, out dird))
            {
                SourceDeclaration.Items.Add(dird = new()
                {
                    Type = typeof(Edata),
                    ItemKey = BentityFilling.TARGET_ITEM_KEY
                });
            }
            dird.EnableAlias = true;
            dird.Alias = String.Empty;
            dird.SpecKey = MetaUtil.BuildKey(TargetBentity);
            dird.ModelComment = runningContext.Kernel.Resource.GetPropertyString(typeof(BentityFilling), nameof(BentityFilling.TargetBentity));
            dird.IsFixed = true;
            SourceDeclaration.Items.MoveTo(dird, 0);
            TargetSourcePrefix = DataItemResource.BuildGlobalName<Edata>(false, Id, BentityFilling.TARGET_ITEM_KEY);

            SourceDeclaration.Initialize(runningContext);
            SourceDeclaration.AddToResource(runningContext, ExpressionResource);

            Filling.EnsureInitialized(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="fillingSettings"></param>
        public void Fill(IRunningContext runningContext, ExpressionContext expressionContext, FillingSettings fillingSettings)
        {
            expressionContext = new ExpressionContext(expressionContext, ExpressionResource);
            Filling.Fill(runningContext, expressionContext, fillingSettings);
        }

        /// <summary>
        /// 创建排序器（不要保存排序器，用完即丢弃）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static IComparer<PredefinedFilling> CreateComparer(IRunningContext runningContext)
        {
            return new Comparer(runningContext);
        }

        #region 预定义装填排序器

        /// <summary>
        /// 
        /// </summary>
        private sealed class Comparer : IComparer<PredefinedFilling>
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
            public int Compare(PredefinedFilling item1, PredefinedFilling item2)
            {
                int result = String.Compare(item1.TargetBentity.DisplayName.Get(runningContext), item2.TargetBentity.DisplayName.Get(runningContext));
                if (result != 0)
                {
                    return result;
                }
                result = String.Compare(item1.ModelComment, item2.ModelComment);
                if (result != 0)
                {
                    return result;
                }
                return Comparer<Comb>.Default.Compare(item1.Id, item2.Id);
            }
        }

        #endregion
    }
}
