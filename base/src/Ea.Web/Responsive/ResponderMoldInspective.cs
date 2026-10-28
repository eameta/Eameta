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
using System.Text;
using Ea.Diagnostics;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ResponderMoldInspective: IInspective
    {
        /// <summary>
        /// 获取诊断信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Inspect(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();
            List<ResponderMold> list = new List<ResponderMold>(ResponderMold.GetManager(runningContext.Kernel).GetAll());
            list.Sort(delegate(ResponderMold mold1, ResponderMold mold2)
                             {
                                 return String.Compare(mold1.Type.FullName, mold2.Type.FullName);
                             });
            builder.AppendFormat("Total {0}", list.Count).AppendLine();
            builder.AppendLine("------------ LIST ------------");
            foreach (ResponderMold mold in list)
            {
                builder.AppendFormat("{0} ({1}) @{2}", mold.Type.FullName, mold.Path, mold.Type.Module.Name).AppendLine();
            }
            return builder.ToString();
        }
    }
}
