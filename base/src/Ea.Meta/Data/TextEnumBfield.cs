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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Primitive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 文本型枚举字段
    /// </summary>
    [Bfield(BfieldCategory.Normal)]
    [ViewCreation(typeof(StringType), Length = INITIAL_LENGTH)]
    [XmlSerializable]
    [GuidAttribute("76ce9b03-5c05-48fa-9fa0-7be752c4b285")] //039bce76055cfa489fa07be752c4b285
    public sealed class TextEnumBfield : AbstractTextBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public const int TEXT_ENUM_MAX_LENGTH = 60;
        /// <summary>
        /// 
        /// </summary>
        public const int MIN_LENGTH = 1;
        /// <summary>
        /// 
        /// </summary>
        public const int INITIAL_LENGTH = 30;

        /// <summary>
        /// 可选项
        /// </summary>
        public string[] Items
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb TextEnumItems
        {
            get;
            set;
        }

        /// <summary>
        /// 获取可选项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ICollection<string> GetItems(IRunningContext runningContext)
        {
            if (!TextEnumItems.IsEmpty)
            {
                Data.TextEnumItems textEnumItems = runningContext.Service<ITextEnumItemsService>().Get(TextEnumItems);
                return textEnumItems.Items ?? Array.Empty<string>();
            }
            return Items ?? Array.Empty<string>();
        }
    }
}
