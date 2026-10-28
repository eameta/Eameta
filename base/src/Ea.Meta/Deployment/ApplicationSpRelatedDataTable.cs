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

using Ea.Data;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Deployment
{
    /// <summary>
    /// 应用包规格初始数据表的连带表
    /// </summary>
    public sealed class ApplicationSpRelatedDataTable
    {
        /// <summary>
        /// 
        /// </summary>
        public Bentity Bentity
        {
            get;
            set;
        }

        /// <summary>
        /// 排除字段名
        /// </summary>
        public string[] ExcludeBfieldNames
        {
            get;
            set;
        }

        /// <summary>
        /// 关联来源字段（即因为该字段关联当前表，导致当前表成为连带表）
        /// </summary>
        public AbstractCiteBfield ByBfield
        {
            get;
            set;
        }
    }
}
