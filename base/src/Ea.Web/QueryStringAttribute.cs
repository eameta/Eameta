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

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage( AttributeTargets.Class, AllowMultiple = true )]
    public sealed class QueryStringAttribute : Attribute
    {
        private readonly string name;
        private readonly Type netType;
        private readonly int length;
        private readonly byte precision;
        private readonly byte scale;
        private readonly bool isRequired;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="netType"></param>
        /// <param name="name"></param>
        /// <param name="isRequired"></param>
        public QueryStringAttribute( string name, Type netType, bool isRequired ) : this(name, netType, 0, 0, 0, isRequired)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="netType"></param>
        /// <param name="length"></param>
        /// <param name="isRequired"></param>
        public QueryStringAttribute(string name, Type netType, int length, bool isRequired) : this(name, netType, length, 0, 0, isRequired)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="netType"></param>
        /// <param name="precision"></param>
        /// <param name="scale"></param>
        /// <param name="isRequired"></param>
        public QueryStringAttribute(string name, Type netType, byte precision, byte scale, bool isRequired): this(name, netType, 0, precision, scale, isRequired)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="netType"></param>
        /// <param name="length"></param>
        /// <param name="precision"></param>
        /// <param name="scale"></param>
        /// <param name="isRequired"></param>
        private QueryStringAttribute(string name, Type netType, int length, byte precision, byte scale, bool isRequired)
        {
            this.name = name;
            this.netType = netType;
            this.length = (length <= 0 ? 200: length);
            this.precision = (precision <= 0 ? (byte)19 : precision);
            this.scale = (scale <= 0 ? (byte)4: scale);
            this.isRequired = isRequired;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get { return name; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Type NetType
        {
            get { return netType; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Length
        {
            get { return length; }
        }

        /// <summary>
        /// 
        /// </summary>
        public byte Precision
        {
            get { return precision; }
        }

        /// <summary>
        /// 
        /// </summary>
        public byte Scale
        {
            get { return scale; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsRequired
        {
            get { return isRequired; }
        }

        /// <summary>
        /// 备注的资源名资源名，通过该资源名实现多语言备注
        /// </summary>
        public string CommentRes
        {
            get;
            set;
        }
    }
}
