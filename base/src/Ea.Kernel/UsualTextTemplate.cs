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
using Ea.Globalization;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    [EnumText]
    [GuidAttribute("92d77403-3033-4317-aba1-b442181d51d9")] //0374d79233301743aba1b442181d51d9
    public enum UsualTextTemplate
    {
        /// <summary>
        /// 新增{0}
        /// </summary>
        Add0,
        /// <summary>
        /// <{0}>
        /// </summary>
        AngleBrackets0,
        /// <summary>
        /// {0}(下一条)
        /// </summary>
        BracketNext0,
        /// <summary>
        /// {0}(上一条)
        /// </summary>
        BracketPrevious0,
        /// <summary>
        /// {0}：
        /// </summary>
        Colon0,
        /// <summary>
        /// {0}：{1}
        /// </summary>
        Colon0_1,
        /// <summary>
        /// 第{0}列
        /// </summary>
        Column0,
        /// <summary>
        /// 配置{0}
        /// </summary>
        Configure0,
        /// <summary>
        /// 创建{0}
        /// </summary>
        Create0,
        /// <summary>
        /// 默认值：{0}
        /// </summary>
        DefaultValue0,
        /// <summary>
        /// 删除{0}
        /// </summary>
        Delete0,
        /// <summary>
        /// {0}详情
        /// </summary>
        Detail0,
        /// <summary>
        /// {0}·{1}
        /// </summary>
        Dot0_1,
        /// <summary>
        /// 启用
        /// </summary>
        Enable0,
        /// <summary>
        /// [异常] {0}
        /// </summary>
        Exception0,
        /// <summary>
        /// 执行{0}次
        /// </summary>
        Execute0Times,
        /// <summary>
        /// 执行{0}次耗时：
        /// </summary>
        Execute0TimesConsumptionColon,
        /// <summary>
        /// {0}项（0在前面时，省略0以便于符合命名规则）
        /// </summary>
        Items,
        /// <summary>
        /// {0}列表
        /// </summary>
        List0,
        /// <summary>
        /// {0}维护
        /// </summary>
        Maintenance,
        /// <summary>
        /// 修改{0}
        /// </summary>
        Modify0,
        /// <summary>
        /// 更多{0}..
        /// </summary>
        More0Ellipsis,
        /// <summary>
        /// 多选{0}
        /// </summary>
        MultipleSelect0,
        /// <summary>
        /// 不支持{0}
        /// </summary>
        NotSupported0,
        /// <summary>
        /// 不使用{0}
        /// </summary>
        NotUse0,
        /// <summary>
        /// 共{0}页
        /// </summary>
        PageCount,
        /// <summary>
        /// 第{0}页
        /// </summary>
        PageNumber,
        /// <summary>
        /// 页码{0}/{1}
        /// </summary>
        PageNumber0Count1,
        /// <summary>
        /// {0}条/页
        /// </summary>
        PageSize0,
        /// <summary>
        /// {0} - 推荐
        /// </summary>
        Recommended0HyphenEnd,
        /// <summary>
        /// 共{0}条记录
        /// </summary>
        Records,
        /// <summary>
        /// 刷新{0}
        /// </summary>
        Refresh0,
        /// <summary>
        /// 参照{0}
        /// </summary>
        ReferTo0,
        /// <summary>
        /// 请求参数{0}
        /// </summary>
        RequestParameter0,
        /// <summary>
        /// 第{0}行
        /// </summary>
        Row0,
        /// <summary>
        /// 单选{0}
        /// </summary>
        SingleSelect0,
        /// <summary>
        /// {0}/{1}
        /// </summary>
        Slash0_1,
        /// <summary>
        /// {0}/{1}/{2}
        /// </summary>
        Slash0_1_2,
        /// <summary>
        /// 启动{0}
        /// </summary>
        Start0,
        /// <summary>
        /// 切换为{0}
        /// </summary>
        SwitchTo0,
        /// <summary>
        /// {0}数量
        /// </summary>
        TheNumberOf0
    }
}
