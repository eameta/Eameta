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

using Ea.Customization;
using Ea.Data;
using Ea.Extensive;
using Ea.FileStoring;
using Ea.Service;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class AbstractFileDiskCustomModify<T>: AbstractFileDiskCustomModify where T: FileDiskCustom, new()
    {
        private HtmlSelect<Type> customTypeSelect;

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

            FileDiskCustom custom = disk.GetCustom(RunningContext);
            if (!(custom is T))
            {
                custom = new T();
                custom.Key = key;
            }
            current.Set<T>((T)custom);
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
        protected internal override void PreRender()
        {
            base.PreRender();

            FileDisk disk = DataContext.Get<FileDisk>();

            PageTitle = Formatter.String(Kernel, UsualTextTemplate.Modify0, GetString<FileDisk>());
            PageSubtitle = disk.DisplayName.Get(RunningContext);

            foreach(Type customType in GetFactory(Kernel).Keys)
            {
                customTypeSelect.AddOption(GetString(customType), customType);
            }
            customTypeSelect.InitialValue = typeof(T);

            Type currentType = customTypeSelect.GetCurrentValue(typeof(T));
            if (currentType != typeof(T))
            {
                // 跳转到相应页面
                Type modifyType;
                if (GetFactory(Kernel).TryFind(currentType, out modifyType))
                {
                    HttpContext.WriteJson4Redirect(RunningContext, new UrlBuilder(Kernel, modifyType).Add(PARAM_KEY, disk.Key));
                    return;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm().AppendTo<OneDimCellPanel>(body.Controls);

            cellPanel.CreateFormTitle(GetPropertyString<FileDisk>(UsualProperty.DISPLAY_NAME));
            cellPanel.CreateFormContent(HtmlText.DisplayName<FileDisk>(null));

            cellPanel.CreateFormTitle("编号");
            cellPanel.CreateFormContent(HtmlText.Eval<FileDisk>(nameof(FileDisk.Key)));

            cellPanel.CreateFormTitle(GetString(UsualText.ModelComment));
            cellPanel.CreateFormContent(HtmlText.Eval<FileDisk>(UsualProperty.MODEL_COMMENT));

            cellPanel.CreateFormTitle("存储类型");
            cellPanel.CreateFormContent(customTypeSelect = new HtmlSelect<Type>());
            customTypeSelect.IsPostBackOnChanged = true;

            cellPanel.CreateFormGroup(GetString(UsualText.Extension));

            CreateProperties(cellPanel);

            ButtonsBar bottom = CreateFoot(Controls);

            HtmlButton button = HtmlButton.CreatePrimary(GetString(UsualText.Save));
            bottom.Right.Add(button);
            button.Submit += Submit;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected virtual void CreateProperties(OneDimCellPanel cellPanel)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void Submit(object sender, ButtonEventArgs args)
        {
            Collect();
            T custom = DataContext.Get<T>();
            Collect(custom);
            RunningContext.Transact(String.Format(GetString(UsualTextTemplate.Modify0), custom.GetType()), Service<ICustomService>().CreateSetCommand(custom));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="custom"></param>
        protected virtual void Collect(T custom)
        {
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_KEY, typeof(int), true)]
    public abstract class AbstractFileDiskCustomModify: AbstractPageControl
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
            return ProductFactory.GetCached<AbstractFileDiskCustomModify>(kernel, AddinTypes.Web);
        }
    }
}
