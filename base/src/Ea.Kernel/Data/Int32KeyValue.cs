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

using Ea.PlainSerialization;
using Ea.Properties;
using Ea.Xml;
using ReverseMarkdown.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("55f1a103-bc0a-4d0b-b8df-29c317b24f09")] //03a1f1550abc0b4db8df29c317b24f09
public sealed class Int32KeyValue
{
    /// <summary>
    /// 
    /// </summary>
    public int Key
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public string Value
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        return $"{Key}.{Value}";
    }

    #region 简单序列化

    /// <summary>
    /// 
    /// </summary>
    internal sealed class PlainSerializer : AbstractPlainSerializer<Int32KeyValue>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, Int32KeyValue value)
        {
            return value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override Int32KeyValue Deserialize(Kernel kernel, string text)
        {
            var parts = text.Split('.', 2);
            if (parts.Length != 2)
            {
                throw new ArgumentException($"格式异常：{text}", nameof(text));
            }

            return new Int32KeyValue()
            {
                Key = int.Parse(parts[0]),
                Value = parts[1]
            };
        }
    }

    #endregion
}
