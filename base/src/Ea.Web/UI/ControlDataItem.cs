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

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    public sealed class ControlDataItem<TValue>
    {
        private readonly string text;
        private readonly TValue value;
        private readonly string group;
        private readonly bool textEncoded;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public ControlDataItem(TValue value) : this(value.ToString(), false, value, null)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="value"></param>
        public ControlDataItem(string text, TValue value): this(text, false, value, null)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="value"></param>
        /// <param name="group"></param>
        public ControlDataItem(string text, TValue value, string @group): this(text, false, value, @group)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="textEncoded"></param>
        /// <param name="value"></param>
        /// <param name="group"></param>
        public ControlDataItem(string text, bool textEncoded, TValue value, string @group)
        {
            this.text = text;
            this.textEncoded = textEncoded;
            this.value = value;
            this.@group = @group;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Text
        {
            get { return text; }
        }

        /// <summary>
        /// 文本是否已进行过编码
        /// </summary>
        public bool TextEncoded
        {
            get { return textEncoded; }
        }

        /// <summary>
        /// 
        /// </summary>
        public TValue Value
        {
            get { return value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Group
        {
            get { return @group; }
        }

        /// <summary>
        /// 副文字
        /// </summary>
        public string Subtext
        {
            get;
            set;
        }

        /// <summary>
        /// 指定呈现内容
        /// </summary>
        public string Content
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        public static List<ControlDataItem<string>> Range(int start, int end)
        {
            List<ControlDataItem<string>> results = new();
            for (int i = start; i <= end; i++)
            {
                results.Add(new ControlDataItem<string>(i.ToString()));
            }
            return results;
        }
    }
}
