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
using Ea.Data;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Operational;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Nav
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("42037003-5b15-4ad1-84b3-7b0fc131899e")] //03700342155bd14a84b37b0fc131899e
    public sealed class MultipleResponderMenuItem: MenuItem
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 操作Id
        /// </summary>
        public Comb OperationId
        {
            get;
            set;
        }

        /// <summary>
        /// 筛选条件
        /// </summary>
        public Expression Condition
        {
            get;
            set;
        }

        /// <summary>
        /// 链接页面
        /// </summary>
        public ResponderKey ResponderKey
        {
            get;
            set;
        }

        /// <summary>
        /// 查询参数
        /// </summary>
        public string RequestParameterName
        {
            get;
            set;
        }

        /// <summary>
        /// 值表达式
        /// </summary>
        public Expression RequestParameterValue
        {
            get;
            set;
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

            try
            {
                BentityOperation bentityOperation = runningContext.Service<IOperationService>().Get<BentityOperation>(OperationId);
                ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(bentityOperation.EntityName).Add(Condition, true);
                foreach (Edata data in Inquiry.List(criteria, null))
                {
                    MenuItemInstance instance = CreateInstance(runningContext);

                    UrlBuilder urlBuilder = UrlBuilder.Create(runningContext, ResponderKey);
                    Responder responder = Responder.Get(runningContext, ResponderKey);
                    ((IEdataLocalizer)responder.GetExtension(runningContext)).AddParametersTo(runningContext, data.DataKey, urlBuilder.Parameters);
                    instance.HRef = urlBuilder.ToAbsoluteUrl(runningContext, httpRequest);
                    instance.DisplayName = data.GetToken(runningContext.Kernel);

                    if (parentInstance != null)
                    {
                        parentInstance.Children.Add(instance);
                    }
                }
            }
            catch(Exception ex)
            {
                if (runningContext.Kernel.SkipMetaError)
                {
                    Logger.Error(this, ex);
                }
                else
                {
                    throw;
                }
            }

            return null;
        }
    }
}
