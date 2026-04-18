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
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Web.Properties;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [OperationResponderExtension(typeof(AddOperation))]
    [GuidAttribute("b6d37403-6e3c-47b7-ba02-42828101ed86")] //0374d3b63c6eb747ba0242828101ed86
    public sealed class AddResponderExtension : AbstractAddResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        public AddResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <param name="addOperation"></param>
        /// <param name="responderId"></param>
        public AddResponderExtension(IRunningContext runningContext, Bentity bentity, AddOperation addOperation, Comb responderId)
            : base(runningContext.Kernel, typeof (Add), bentity, addOperation, responderId)
        {
        }

        /// <summary>
        /// 尝试获取默认的响应者扩展（用于自动生成布局时获取默认链接目标）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="addOperationId"></param>
        /// <param name="addExtension"></param>
        /// <returns></returns>
        public static bool TryGetDefault(IRunningContext runningContext, Comb addOperationId, out AddResponderExtension addExtension)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            ResponderMold addMold = ResponderMold.GetManager(runningContext.Kernel).Get(typeof (Add));
            foreach (Responder responder in addMold.GetResponders(runningContext))
            {
                AddResponderExtension extension = (AddResponderExtension) responder.GetExtension(runningContext);
                if (extension.OperationId == addOperationId)
                {
                    addExtension = extension;
                    return true;
                }
            }

            addExtension = null;
            return false;
        }
    }
}