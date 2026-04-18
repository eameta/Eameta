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

using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Validating
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("49078403-9b4a-42fc-9cbb-8ce4c51b7c44")] //038407494a9bfc429cbb8ce4c51b7c44
    public sealed class BentityValidatingScene
    {
        /// <summary>
        /// 数据状态
        /// </summary>
        public DataStatus DataStatus
        {
            get;
            set;
        }

        /// <summary>
        /// 时机
        /// </summary>
        public BentityValidatingMoment Moment
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string BuildKey()
        {
            return BuildKey(DataStatus, Moment);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataStatus"></param>
        /// <param name="moment"></param>
        /// <returns></returns>
        public static string BuildKey(DataStatus dataStatus, BentityValidatingMoment moment)
        {
            return $"{dataStatus}.{moment}";
        }
    }
}
