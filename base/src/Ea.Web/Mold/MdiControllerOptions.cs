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

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("09d77403-8a69-4bc0-8faa-a852776c34b3")] //0374d709698ac04b8faaa852776c34b3
    public sealed class MdiControllerOptions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="center"></param>
        public MdiControllerOptions(string center)
        {
            Center = center;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Center
        {
            get;
        }
    }
}
