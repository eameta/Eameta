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

using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Text
{
    /// <summary>
    /// 特殊字符节点
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("73fd7d03-60f5-425b-86ce-40845cac575f")] //037dfd73f5605b4286ce40845cac575f
    public sealed class TextBuildingSpecialNode: TextBuildingNode
    {
        /// <summary>
        /// 
        /// </summary>
        public TextSpecialType Type
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(1)]
        public int Count
        {
            get;
            set;
        } = 1;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="builder"></param>
        protected override void DryRunItSelf(IRunningContext runningContext, StringBuilder builder)
        {
            builder.Append(GetValue(runningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return $"{Prefix}{Formatter.String(runningContext.Kernel, UsualTextTemplate.AngleBrackets0, runningContext.Kernel.Resource.GetString(Type))}{Suffix}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override string EvaluateItSelf(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return GetValue(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private string GetValue(IRunningContext runningContext)
        {
            if (Count > 0)
            {
                switch (Type)
                {
                    case TextSpecialType.Space:
                        return new string(' ', Count);

                    case TextSpecialType.NewLine:
                        return Formatter.Repeat(Environment.NewLine, Count);
                }
            }
            return String.Empty;
        }
    }
}
