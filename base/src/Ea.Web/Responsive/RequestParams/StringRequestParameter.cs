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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Primitive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Web.Responsive.RequestParams
{
    /// <summary>
    /// 字符串请求参数
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("3e0d6f03-5f63-4322-96f9-35f5953be7c7")] //036f0d3e635f224396f935f5953be7c7
    public sealed class StringRequestParameter : RequestParameter<String>
    {
        private int maxLength = 100;
        private StringType dataType;

        /// <summary>
        /// 最大长度
        /// </summary>
        public int MaxLength
        {
            get { return maxLength; }
            set
            {
                maxLength = Math.Max(1, value);
                if (dataType != null && dataType.Length != maxLength)
                {
                    dataType = null;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override DataType DataType
        {
            get { return dataType ?? (dataType = new StringType(MaxLength)); }
        }
    }
}
