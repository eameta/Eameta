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
using System.IO;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class IndentStringWriter: StringWriter
    {
        private readonly string padding;
        private int indent;
        private string linePadding;
        private bool newLine = true;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="padding"></param>
        public IndentStringWriter(StringBuilder builder, string padding): base(builder)
        {
            this.padding = padding;
            linePadding = string.Empty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IndentStringWriter Indent()
        {
            indent++;
            linePadding += padding;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IndentStringWriter Unindent()
        {
            if (indent > 0)
            {
                indent--;
                linePadding = linePadding.Substring(0, linePadding.Length - padding.Length);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        public override Encoding Encoding
        {
            get { return Encoding.Unicode; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public override void Write(char value)
        {
            if (newLine)
            {
                // 写入缩进
                base.Write(linePadding);
                newLine = false;
            }
            base.Write(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public override void Write(string value)
        {
            if (newLine)
            {
                // 写入缩进
                base.Write(linePadding);
                newLine = false;
            }
            base.Write(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="index"></param>
        /// <param name="count"></param>
        public override void Write(char[] buffer, int index, int count)
        {
            if (newLine)
            {
                // 写入缩进
                base.Write(linePadding);
                newLine = false;
            }
            base.Write(buffer, index, count);
        }

        /// <summary>
        /// 
        /// </summary>
        public override void WriteLine()
        {
            base.WriteLine();
            newLine = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public override void WriteLine(string value)
        {
            base.WriteLine(value);
            newLine = true;
        }
    }
}
