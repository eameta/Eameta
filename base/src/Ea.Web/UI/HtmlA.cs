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
using Ea.Json;
using Ea.Net;
using Ea.Text;
using Ea.Web.Responsive;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 超链接控件
    /// </summary>
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.A)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Usual))]
    [GuidAttribute("abd77403-cd4b-49b3-be8f-c35cf0c0d125")] //0374d7ab4bcdb349be8fc35cf0c0d125
    public sealed class HtmlA : AbstractHtmlA
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlA()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public override string Href { get => base.Href; set => base.Href = value; }

        /// <summary>
        /// 
        /// </summary>
        public bool HrefEvaluable
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string GetHref(IRunningContext runningContext)
        {
            if (!HrefEvaluable)
            {
                return base.GetHref(runningContext);
            }

            if (string.IsNullOrEmpty(Href) || !DynamicText.ContainsExpression(Href) )
            {
                return Href;
            }

            DynamicText dynamicText = new DynamicText(Href);
            return dynamicText.Evaluate(runningContext, CreateExpressionContext());
        }

        #region 静态方法 - 创建控件

        /// <summary>
        /// 创建目标页面的链接
        /// </summary>
        /// <typeparam name="T">目标页面类型</typeparam>
        /// <param name="runningContext"></param>
        /// <param name="text">内容文本，为null时采用类型资源名</param>
        /// <returns></returns>
        public static HtmlA Create<T>(IRunningContext runningContext, string text = null)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            HtmlA hyperlink = new HtmlA();
            if (text == null)
            {
                text = runningContext.Kernel.Resource.GetString(typeof(T)) ?? typeof(T).Name;
            }
            hyperlink.Content = text;
            hyperlink.ResponderKey = Responder.Get<T>(runningContext).Key;
            return hyperlink;
        }

        #endregion
    }
}
