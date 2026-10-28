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
using System.Diagnostics;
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
    [EntityResponderExtension(HasId = NullableBoolean.True, IsTable = NullableBoolean.True)]
    [OperationResponderExtension(typeof(MutateOperation))]
    public abstract class MutateOperationResponderExtension : BentityOperationResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        protected MutateOperationResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="moldType"></param>
        /// <param name="bentity"></param>
        /// <param name="mutateOperation"></param>
        /// <param name="responderId"></param>
        protected MutateOperationResponderExtension(Kernel kernel, Type moldType, Bentity bentity, MutateOperation mutateOperation, Comb responderId)
            : base(kernel, moldType, bentity.Entity, mutateOperation, responderId)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public MutateOperation MutateOperation
        {
            get { return (MutateOperation)BentityOperation; }
        }
    }
}