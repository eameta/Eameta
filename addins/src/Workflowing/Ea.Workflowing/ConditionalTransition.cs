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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Workflowing
{
    /// <summary>
    /// 条件转移
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("dbd57403-0afb-4540-9924-603f901fe8e5")] //0374d5dbfb0a40459924603f901fe8e5
    public sealed class ConditionalTransition : Transition
    {
        /// <summary>
        /// 
        /// </summary>
        public ConditionalTransition()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="toActivityId"></param>
        public ConditionalTransition(Comb toActivityId)
        {
            Id = Comb.NewComb();
            ToActivityId = toActivityId;
        }

        /// <summary>
        /// 条件
        /// </summary>
        public Expression Condition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            if (Expression.IsNullOrEmpty(Condition))
            {
                return Formatter.String(runningContext.Kernel, UsualTextTemplate.AngleBrackets0, UsualText.Empty);
            }

            return ExpressionDisplayTextPlain.Get(runningContext, Parent.ExpressionResource, Condition, ExpressionDisplayOptions.Default);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (Expression.IsNullOrEmpty(Condition))
            {
                Error = "未设置条件";
            }
        }
    }
}
