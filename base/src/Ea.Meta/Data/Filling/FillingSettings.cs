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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class FillingSettings
    {
        /// <summary>
        /// 
        /// </summary>
        public readonly static FillingSettings Default = new FillingSettings(true);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fillingIsland"></param>
        public FillingSettings(bool fillingIsland)
        {
            FillingIsland = fillingIsland;
        }

        /// <summary>
        /// 是否装填数据岛（如子表装填可能是装填后和已有数据对比用，并不一定是正式装填，所以先不能装填到数据岛）
        /// </summary>
        public bool FillingIsland
        {
            get;
        }
    }
}
