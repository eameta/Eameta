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

namespace Ea.Data
{
    /// <summary>
    /// 值与显示文本
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("8f647003-1aa4-47bd-ae9d-7036719be05a")] //0370648fa41abd47ae9d7036719be05a
    public sealed class ValueDisplay
    {
        /// <summary>
        /// 
        /// </summary>
        public ValueDisplay()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="display"></param>
        public ValueDisplay(string value, string display)
        {
            Value = value;
            Display = display;
        }

        /// <summary>
        /// 值
        /// </summary>
        public string Value
        {
            get;
            set;
        }

        /// <summary>
        /// 显示文本
        /// </summary>
        public string Display
        {
            get;
            set;
        }
    }

    /// <summary>
    /// 文本与值包装，主要用于下拉选项框的下拉选项
    /// </summary>
    public sealed class ValueDisplay<T>
    {
        private readonly T value;
        private readonly string text;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="value"></param>
        private ValueDisplay(string text, T value)
        {
            this.text = text;
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Text
        {
            get { return text; }
        }

        /// <summary>
        /// 
        /// </summary>
        public T Value
        {
            get { return value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return text ?? value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static ValueDisplay<T> Create(string text, T value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            return new ValueDisplay<T>(text, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static ValueDisplay<T> Create(Kernel kernel, T value)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return new ValueDisplay<T>(kernel.Resource.GetString(value), value);
        }
    }
}
