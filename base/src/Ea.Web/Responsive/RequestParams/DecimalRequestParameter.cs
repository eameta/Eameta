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
    /// 高精度数请求参数
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("36d68203-9ca8-4bfd-85d6-27ae0f692398")] //0382d636a89cfd4b85d627ae0f692398
    public sealed class DecimalRequestParameter : RequestParameter<Decimal>
    {
        private byte precision = 19;
        private byte scale = 2;
        private DecimalType dataType;

        /// <summary>
        /// 精度
        /// </summary>
        public byte Precision
        {
            get { return precision; }
            set
            {
                precision = Math.Max((byte)1, value);
                if (dataType != null && dataType.Precision != precision)
                {
                    dataType = null;
                }
            }
        }

        /// <summary>
        /// 小数位
        /// </summary>
        public byte Scale
        {
            get { return scale; }
            set
            {
                scale = Math.Max((byte)0, value);
                if (dataType != null && dataType.Scale != scale)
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
            get { return dataType ??= new DecimalType(Precision, Scale); }
        }
    }
}
