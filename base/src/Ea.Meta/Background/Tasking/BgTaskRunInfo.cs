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
using System.Threading.Tasks;

namespace Ea.Background.Tasking
{
    /// <summary>
    /// 任务运行信息
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("0cab8303-f95c-47d2-a1b7-0e131f8ffc17")] //0383ab0c5cf9d247a1b70e131f8ffc17
    public sealed class BgTaskRunInfo
    {
        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get; set;
        }

        /// <summary>
        /// 备注
        /// </summary>
        public string Comment
        {
            get; set;
        }

        /// <summary>
        /// 任务准备开始时间
        /// </summary>
        public DateTime PrepareStart
        {
            get; set;
        } = DateTime.MaxValue;

        /// <summary>
        /// 任务准备结束时间
        /// </summary>
        public DateTime PrepareEnd
        {
            get; set;
        } = DateTime.MaxValue;

        /// <summary>
        /// 任务开始时间
        /// </summary>
        public DateTime Start
        {
            get; set;
        } = DateTime.MaxValue;

        /// <summary>
        /// 任务结束时间
        /// </summary>
        public DateTime End
        {
            get; set;
        } = DateTime.MaxValue;

        /// <summary>
        /// 子项数
        /// </summary>
        public int ItemTotal
        {
            get; set;
        }

        /// <summary>
        /// 第一个子项
        /// </summary>
        public Comb FirstItem
        {
            get; set;
        }

        /// <summary>
        /// 当前子项（尚未处理）
        /// </summary>
        public Comb CurrentItem
        {
            get; set;
        }

        /// <summary>
        /// 已完成子项数
        /// </summary>
        public int ItemCompletedCount
        {
            get; set;
        }

        /// <summary>
        /// 已失败子项数
        /// </summary>
        public int ItemFailureCount
        {
            get; set;
        }

        /// <summary>
        /// 是否错误（不含子项错误）
        /// </summary>
        public bool IsError
        {
            get; set;
        }

        /// <summary>
        /// 任务异常（区别于任务子项异常）
        /// </summary>
        public string ErrorMsg
        {
            get; set;
        }

        /// <summary>
        /// 是否忽略子项错误
        /// </summary>
        public bool IgnoreItemError
        {
            get; set;
        }

        /// <summary>
        /// 耗时预估简介（仅用于展现）
        /// </summary>
        public string TimeconsumingBrief
        {
            get;
            set;
        }
    }
}
