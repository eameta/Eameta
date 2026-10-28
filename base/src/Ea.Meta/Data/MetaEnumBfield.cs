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
    /// 元枚举字段
    /// </summary>
    [Bfield(BfieldCategory.Normal)]
    [ViewCreation(typeof(Int32Type))]
    [XmlSerializable]
    [GuidAttribute("76ce9b03-5c05-48fa-9fa0-7be752c4b285")] //039bce76055cfa489fa07be752c4b285
    public sealed class MetaEnumBfield : AbstractInt32Bfield
    {
        /// <summary>
        /// 
        /// </summary>
        public Comb Items
        {
            get;
            set;
        }

        /// <summary>
        /// 不允许空值
        /// </summary>
        [XmlIgnore]
        public override bool IsEmptiable
        {
            get => false;
            set { }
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
            if (value is int int32Value)
            {
                if (GetItems(runningContext).TryGet(int32Value, out var item))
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
        public MetaEnumItemCollection GetItems(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Service<IMetaEnumItemsService>().Get(Items).Items;
        }
    }
}
