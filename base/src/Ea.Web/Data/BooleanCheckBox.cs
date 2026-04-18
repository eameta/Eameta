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

using Ea.Data;
using Ea.Web.UI;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Data
{
    /// <summary>
    /// 布尔切换控件（针对数据上下文中的布尔值）
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Data)]
    [GuidAttribute("99d78203-a735-4d1a-aca4-3138cea145f9")] //0382d79935a71a4daca43138cea145f9
    public sealed class BooleanCheckBox: HtmlInputBooleanCheckBox, IDataControl
    {
        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(Data1 = typeof(bool), DataType2 = typeof(DataItemResource))]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool InitialChecked
        {
            get
            {
                if (IsDesigningControl)
                {
                    return base.InitialChecked;
                }
                else if (DataContext.Contains<bool>(DataName))
                {
                    return DataContext.Get<bool>(DataName);
                }
                return base.InitialChecked;
            }
            set => base.InitialChecked = value;
        }

        /// <summary>
        /// 收集数据
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            if (TryGetPost(out bool isChecked))
            {
                DataContext.Set<bool>(DataName, isChecked);
            }
            else
            {
                DataContext.Set<bool>(DataName, false);
            }
        }
    }
}
