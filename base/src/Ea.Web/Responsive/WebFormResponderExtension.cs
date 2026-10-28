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

using Ea.Meta;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// WebForm页面响应者扩展
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class WebFormResponderExtension<T> : WebFormResponderExtension where T : AbstractDesignablePageControl
    {
        /// <summary>
        /// 
        /// </summary>
        protected WebFormResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="responderId"></param>
        protected WebFormResponderExtension(Kernel kernel, Comb responderId) : base(kernel, typeof(T), responderId)
        {
        }
    }

    /// <summary>
    /// WebForm响应者基类
    /// </summary>
    [MetaModelRequires(typeof(Presence), typeof(Module))]
    [GuidAttribute("73587803-ec2c-4507-bb4c-2936f43c9225")] //037858732cec0745bb4c2936f43c9225
    public class WebFormResponderExtension: ResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        public WebFormResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="moldType"></param>
        /// <param name="responderId"></param>
        protected WebFormResponderExtension(Kernel kernel, Type moldType, Comb responderId) : base(kernel, moldType, responderId)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(FormType.Auto)]
        public FormType FormType
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public FormType GetFormType()
        {
            if (FormType != FormType.Auto)
            {
                return FormType;
            }

            return Responder.Mold.FormType != FormType.Auto ? Responder.Mold.FormType : FormType.Normal;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(PageStyle.Auto)]
        public PageStyle PageStyle
        {
            get;
            set;
        } = PageStyle.Auto;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public PageStyle GetPageStyle()
        {
            if (PageStyle != PageStyle.Auto)
            {
                return PageStyle;
            }

            return Responder.Mold.PageStyle != PageStyle.Auto ? Responder.Mold.PageStyle : PageStyle.Fluid;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override bool IsHeight100()
        {
            return base.IsHeight100() || (PageStyle & (PageStyle.Height100 | PageStyle.Height100R)) > 0;
        }

        /// <summary>
        /// 母版页标识
        /// </summary>
        public MasterPagePresenceKey MasterPageKey
        {
            get;
            set;
        }

        /// <summary>
        /// 页面内嵌样式
        /// </summary>
        [XmlIgnoreValue("")]
        public string Css
        {
            get;
            set;
        }

        /// <summary>
        /// 焦点序数，0表示不获得焦点，正数表示正序第n个控件获得焦点，负数表示逆序第n个控件获得焦点
        /// </summary>
        [XmlIgnoreValue(0)]
        public virtual int FocusOrdinal
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="models"></param>
        protected override void InnerRegisterMetaModel(IRunningContext runningContext, ICollection<IMetaModel> models)
        {
            base.InnerRegisterMetaModel(runningContext, models);
            if (MasterPageKey != null)
            {
                if (MasterPageKey.TryGet(runningContext, out Presence presence))
                {
                    models.Add(presence);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParsePrimaryDependantLevel(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = base.ParsePrimaryDependantLevel(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            if (MasterPageKey != null && targetModel is MasterPagePresence masterPagePresence && MasterPageKey == (MasterPagePresenceKey)masterPagePresence.Key)
            {
                return (MaxDependentLevel(level, MetaModelDependentLevel.Breakable), this);
            }
            return (MetaModelDependentLevel.None, this);
        }

    }
}
