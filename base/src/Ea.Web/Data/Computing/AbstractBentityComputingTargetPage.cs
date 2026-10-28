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

using Ea.Data;
using Ea.Data.Computing;
using Ea.Extensive;
using Ea.Web;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Data.Computing
{

    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBentityComputingTargetPage<T> : AbstractBentityComputingTargetPage where T: BentityComputingTarget
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            string entityName = QueryString.GetString(PARAM_ENTITY_NAME);
            T target;
            if (Service<IBentityComputingService>().TryGetTarget<T>(entityName, out target))
            {
                current.Set(target);
            }
            else
            {
                throw new CodeException(string.Format("{0} has no {1}.", entityName, typeof(T).Name));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<T>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            PageTitle = GetString<T>();
            PageSubtitle = GetBentity(DataContext.Get<T>().TargetEntityName).GetDesigningDisplayName(RunningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default);

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm().AppendTo<OneDimCellPanel>(body.Controls);
            CreateProperties(cellPanel);

            body.Controls.Add(new ComputingsPanel());
            CreateBodyControls(body);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected virtual void CreateProperties(OneDimCellPanel cellPanel)
        {
            cellPanel.CreateFormTitle(GetPropertyString<BentityComputingTarget>(nameof(BentityComputingTarget.TargetEntityName)));
            cellPanel.CreateBody(HtmlText.EvalDesigningDisplayName<T>(nameof(BentityComputingTarget.TargetBentity)));

            cellPanel.CreateFormTitle(GetPropertyString<T>(nameof(BentityComputingTarget.ComputingCount)));
            cellPanel.CreateBody(HtmlText.Eval<T>(nameof(BentityComputingTarget.ComputingCount)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="body"></param>
        protected virtual void CreateBodyControls(HtmlDiv body)
        {
        }


        /// <summary>
        /// 
        /// </summary>
        private sealed class ComputingsPanel : Control
        {
            public ComputingsPanel() : base(DataResourceCreatingType.InheritClearMulti)
            {
                HtmlFieldset fieldset = new HtmlFieldset().AddCss(FieldsetCssName.Normal).As<HtmlFieldset>();
                fieldset.AddTitle("来源计算模型");
                fieldset.Body.Add(new BentityComputingListView());
                fieldset.AppendTo(Controls);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="parent"></param>
            /// <param name="current"></param>
            protected override void DataContextInitialize(DataContext parent, DataContext current)
            {
                base.DataContextInitialize(parent, current);
                current.SetMulti(current.Get<T>().Computings);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="parent"></param>
            /// <param name="current"></param>
            protected override void DataResourceInitialize(DataResource parent, DataResource current)
            {
                base.DataResourceInitialize(parent, current);
                current.AddMulti<BentityComputing>();
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryStringAttribute(PARAM_ENTITY_NAME, typeof(string), true)]
    public abstract class AbstractBentityComputingTargetPage: AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_ENTITY_NAME = "entity";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal static ProductFactory GetProductFactory(Kernel kernel)
        {
            return ProductFactory.GetCached<AbstractBentityComputingTargetPage>(kernel);
        }
    }
}
