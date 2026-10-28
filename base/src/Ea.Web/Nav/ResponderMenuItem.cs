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
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Expressive;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Nav
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("1ed77403-4bff-4ae2-868d-3720c0f13251")] //0374d71eff4be24a868d3720c0f13251
    public sealed class ResponderMenuItem: MenuItem
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        ResponderKey responderKey;
        private QueryStringFilling queryStringFilling;

        /// <summary>
        /// 
        /// </summary>
        public ResponderKey ResponderKey
        {
            get => responderKey;
            set
            {
                if (queryStringFilling != null)
                {
                    queryStringFilling.ResponderKey = value;
                }
                responderKey = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public QueryStringFilling QueryStringFilling
        {
            get => queryStringFilling ?? SetQueryStringFilling(new QueryStringFilling());
            set => SetQueryStringFilling(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filling"></param>
        /// <returns></returns>
        private QueryStringFilling SetQueryStringFilling(QueryStringFilling filling)
        {
            if (filling != null)
            {
                filling.SetParentMetaModel(this);
                filling.PropertyName = nameof(QueryStringFilling);
                filling.ResponderKey = responderKey;
            }
            return queryStringFilling = filling;
        }

        /// <summary>
        /// 创建当前菜单的实例，并加入到父实例中
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="parentInstance"></param>
        /// <returns></returns>
        internal override MenuItemInstance BuildInstanceImpl(IRunningContext runningContext, HttpRequest httpRequest, MenuItemInstance parentInstance)
        {
            if (ResponderKey.IsEmpty)
            {
                return null;
            }

            Responder responder;
            try
            {
                responder = Responder.Get(runningContext, ResponderKey);
            }
            catch (Exception ex)
            {
                if (runningContext.Kernel.Properties.ConfigurationSection.Designable)
                {
                    // 仅在可设计情况下报错，因为存在设计类菜单在关闭设计时无法加载的正常情况
                    Logger.Error(this, $"找不标识为{ResponderKey}的响应者。", ex);
                }
                return null;
            }

            if (!responder.Check(runningContext, true))
            {
                return null;
            }

            MenuItemInstance instance = CreateInstance(runningContext);

            UrlBuilder urlBuilder = new UrlBuilder(responder);
            if (QueryStringFilling != null && !QueryStringFilling.IsEmpty)
            {
                ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource.Create(runningContext, true));
                QueryStringFilling.Execute(runningContext, expressionContext, urlBuilder.Parameters);
            }

            instance.HRef = urlBuilder.ToAbsoluteUrl(runningContext, httpRequest);

            if (parentInstance != null)
            {
                parentInstance.Children.Add(instance);
            }

            return instance;
        }
    }
}
