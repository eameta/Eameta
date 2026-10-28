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
using Ea.Extensive;
using Ea.FileStoring;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class AbstractFileDiskCustomDetail<T>: AbstractFileDiskCustomDetail where T: FileDiskCustom
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            int key = QueryString.Get<int>(PARAM_KEY);
            FileDisk disk = Service<IFileDiskService>().Get(key);
            current.Set(disk);
            current.Set<T>((T)disk.GetCustom(RunningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<FileDisk>().Add<T>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void Ready()
        {
            base.Ready();
            FileDisk disk = Service<IFileDiskService>().Get(QueryString.Get<int>(PARAM_KEY));
            Type customType = disk.GetCustom(RunningContext).GetType();
            if (typeof(T) != customType)
            {
                Type detailType;
                if (GetFactory(Kernel).TryFind(customType, out detailType))
                {
                    HttpContext.WriteJson4Redirect(RunningContext, new UrlBuilder(Kernel, detailType).Add(PARAM_KEY, disk.Key));
                    return;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            FileDisk disk = DataContext.Get<FileDisk>();

            PageTitle = Formatter.String(Kernel, UsualTextTemplate.Detail0, GetString<FileDisk>());
            PageSubtitle = disk.DisplayName.Get(RunningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            Type modifyType;
            if (AbstractFileDiskCustomModify.GetFactory(Kernel).TryFind(typeof(T), out modifyType))
            {
                new HtmlA()
                    .SetResponder(modifyType)
                    .AddDataBinding<FileDisk>((htmlA, disk) => { htmlA.AddParameter(AbstractFileDiskCustomModify.PARAM_KEY, disk.Key); })
                    .SetContent(GetString(UsualText.Modify))
                    .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary)
                    .AppendTo(head.Right);
            }

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm().AppendTo<OneDimCellPanel>(body.Controls);

            cellPanel.CreateFormTitle(GetPropertyString<FileDisk>(UsualProperty.DISPLAY_NAME));
            cellPanel.CreateFormContent(HtmlText.DisplayName<FileDisk>(null));

            cellPanel.CreateFormTitle("编号");
            cellPanel.CreateFormContent(HtmlText.Eval<FileDisk>(nameof(FileDisk.Key)));

            cellPanel.CreateFormTitle(GetString(UsualText.ModelComment));
            cellPanel.CreateFormContent(HtmlText.Eval<FileDisk>(UsualProperty.MODEL_COMMENT));

            cellPanel.CreateFormTitle("存储类型");
            cellPanel.CreateFormContent().SetContent(GetString<T>());

            CreateProperties(cellPanel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected virtual void CreateProperties(OneDimCellPanel cellPanel)
        {
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_KEY, typeof(int), true)]
    public abstract class AbstractFileDiskCustomDetail: AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_KEY = "key";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal static ProductFactory GetFactory(Kernel kernel)
        {
            return ProductFactory.GetCached<AbstractFileDiskCustomDetail>(kernel, AddinTypes.Web);
        }
    }
}
