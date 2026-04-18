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
using System.Runtime.InteropServices;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Data)]
    [GuidAttribute("b27b8a03-59bb-4b24-82f0-482162e0f29f")] //038a7bb2bb59244b82f0482162e0f29f
    public sealed class DataBatchCriteriaChoiceCheckBox : HtmlInputCheckBox
    {
        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(Data1 = typeof(ICriteria), DataType2 = typeof(DataItemResource))]
        public string CriteriaDataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(Data1 = typeof(IEdataChoice), DataType2 = typeof(DataItemResource))]
        public string ChoiceDataName
        {
            get;
            set;
        }

        /// <summary>
        /// 收集数据
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            if (!DataContext.Contains<IEdataChoice>(ChoiceDataName)
                || !DataContext.Contains<ICriteria>(CriteriaDataName))
            {
                return;
            }

            if (TryGetPost(out bool isChecked) && isChecked)
            {
                ICriteria criteria = DataContext.Get<ICriteria>(CriteriaDataName);
                EdataChoiceCriteria dbcc = new(criteria);
                DataContext.Set<IEdataChoice>(ChoiceDataName, dbcc);
            }
        }
    }
}