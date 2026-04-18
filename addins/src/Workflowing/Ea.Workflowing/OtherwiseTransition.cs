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
using Ea.Xml;

namespace Ea.Workflowing
{
    /// <summary>
    /// 缺省连接弧（仅当其它连接弧无效时才生效）
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("92d77403-aeba-4f80-acd7-d1ce3beb915c")] //0374d792baae804facd7d1ce3beb915c
    public sealed class OtherwiseTransition: Transition
    {
        /// <summary>
        /// 
        /// </summary>
        public OtherwiseTransition()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="toActivityId"></param>
        public OtherwiseTransition(Comb toActivityId)
        {
            Id = Comb.NewComb();
            ToActivityId = toActivityId;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            return runningContext.GetString(GetType());
        }
    }
}
