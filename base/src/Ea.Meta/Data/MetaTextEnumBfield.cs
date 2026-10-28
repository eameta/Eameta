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
using Ea.UI;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 文本元枚举字段
    /// </summary>
    [Bfield(BfieldCategory.Other)]
    [ViewCreation(typeof(StringType), Length = INITIAL_LENGTH)]
    [XmlSerializable]
    [GuidAttribute("43028419-ce2b-4bf9-b4c9-ccbab06c6cc4")] //198402432bcef94bb4c9ccbab06c6cc4
    public sealed class MetaTextEnumBfield : AbstractTextBfield
    {
        /// <summary>
        /// 实体字段的初始长度
        /// </summary>
        public const int INITIAL_LENGTH = 20;

        /// <summary>
        /// 文本元枚举项集标识
        /// </summary>
        public Comb Items
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override TextAlign DefaultTextAlign => TextAlign.Center;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, object value, string formatString)
        {
            if (value is string key)
            {
                if (GetItems(runningContext).TryGet(key, out var item))
                {
                    return item.DisplayName.Get(runningContext);
                }
            }
            return runningContext.Kernel.Plain.Serialize(value);
        }

        /// <summary>
        /// 获取可选项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public MetaTextEnumItemCollection GetItems(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Service<IMetaTextEnumItemsService>().Get(Items).Items;
        }
    }
}
