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

using System.Runtime.InteropServices;

namespace Ea.Web.UI
{
    /// <summary>
    /// 数据选择控件需要的信息（包括单选和多选）
    /// </summary>
    [DataItemResource]
    [TypeAbbreviation(nameof(BatchChoice))]
    [GuidAttribute("f5119d03-47eb-4584-ab6d-b12193b097e6")] //039d11f5eb478445ab6db12193b097e6
    public sealed class BatchChoice
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="checkboxName"></param>
        /// <param name="inputClientId"></param>
        /// <param name="inputUniqueId"></param>
        /// <param name="className"></param>
        /// <param name="multiple"></param>
        public BatchChoice(string checkboxName, string inputClientId, string inputUniqueId, bool multiple)
        {
            CheckboxName = checkboxName;
            InputClientId = inputClientId;
            InputUniqueId = inputUniqueId;
            Multiple = multiple;
        }

        /// <summary>
        /// 
        /// </summary>
        public string CheckboxName
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string InputClientId
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string InputUniqueId
        {
            get;
        }

        /// <summary>
        /// 是否多选
        /// </summary>
        public bool Multiple
        {
            get;
        }
    }
}
