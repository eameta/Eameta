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
using Ea.Expressive;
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
            string displayText = GetValueDisplayText(runningContext, value);
            if (displayText != null)
            {
                return displayText;
            }
            return runningContext.Kernel.Plain.Serialize(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressions"></param>
        protected override void AddCandidateExpressions(IRunningContext runningContext, ICollection<DisplayNamedExpressions> expressions)
        {
            // 元枚举项先加入：GetCandidateExpressions 去重时保留首次出现的候选，
            // 因此与元枚举项同值的 Int32 固定项（0/最大值/最小值）会被忽略。
            if (TryGetItems(runningContext, out MetaEnumItemCollection items))
            {
                foreach (MetaEnumItem item in items)
                {
                    string displayName = item.DisplayName.Get(runningContext);
                    if (!string.IsNullOrEmpty(displayName))
                    {
                        expressions.Add(new DisplayNamedExpressions(displayName, new Int32Expression(item.Id)));
                    }
                }
            }
            base.AddCandidateExpressions(runningContext, expressions);
        }

        /// <summary>
        /// 尝试获取元枚举项集（项集为空或不存在时返回 false）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool TryGetItems(IRunningContext runningContext, out MetaEnumItemCollection items)
        {
            items = null;
            if (Items.IsEmpty)
            {
                return false;
            }
            try
            {
                items = GetItems(runningContext);
                return true;
            }
            catch (KeyNotFoundException)
            {
                return false;
            }
        }

        /// <summary>
        /// 获取值对应的元枚举项显示名
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <param name="displayName"></param>
        /// <returns></returns>
        public bool TryGetItemDisplayName(IRunningContext runningContext, int value, out string displayName)
        {
            MetaEnumItemCollection items = null;
            TryGetItems(runningContext, out items);
            return TryGetItemDisplayName(runningContext, items, value, out displayName);
        }

        /// <summary>
        /// 从指定项集获取值对应的元枚举项显示名
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="items"></param>
        /// <param name="value"></param>
        /// <param name="displayName"></param>
        /// <returns></returns>
        internal static bool TryGetItemDisplayName(IRunningContext runningContext, MetaEnumItemCollection items, int value, out string displayName)
        {
            displayName = null;
            if (items == null || !items.TryGet(value, out MetaEnumItem item))
            {
                return false;
            }
            displayName = item.DisplayName.Get(runningContext);
            return !string.IsNullOrEmpty(displayName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public override string GetValueDisplayText(IRunningContext runningContext, object value)
        {
            if (value is int int32Value && TryGetItemDisplayName(runningContext, int32Value, out string displayName))
            {
                return displayName;
            }
            return null;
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
