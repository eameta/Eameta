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
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [OperationResponderExtension(typeof(QueryOperation))]
    [EntityResponderExtension(HasId = NullableBoolean.True)]
    [XmlSerializable]
    [GuidAttribute("3dd77403-a9ea-4bfb-82be-2a5e5910d009")] //0374d73deaa9fb4b82be2a5e5910d009
    public sealed class DetailResponderExtension : AbstractDetailResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        public DetailResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <param name="operation"></param>
        /// <param name="responderId"></param>
        public DetailResponderExtension(IRunningContext runningContext, Bentity bentity, BentityOperation operation, Comb responderId)
            : base(runningContext, typeof(Detail), bentity, operation, responderId)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static DetailResponderExtension FindFirst(IRunningContext runningContext, string entityName)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(entityName), entityName);

            foreach (Responder responder in ResponderMold.GetManager(runningContext.Kernel).Get(typeof (Detail)).GetResponders(runningContext))
            {
                DetailResponderExtension detailResponderExtension = (DetailResponderExtension) responder.GetExtension(runningContext);
                if (detailResponderExtension.EntityName == entityName)
                {
                    return detailResponderExtension;
                }
            }
            return null;
        }
    }
}