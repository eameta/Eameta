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

namespace Ea.Web.Authentication;

/// <summary>
/// 登录成功后执行的动作类型
/// </summary>
public enum LoginSuccessActionType
{
    /// <summary>
    /// 跳转
    /// </summary>
    Redirect,
    /// <summary>
    /// 刷新
    /// </summary>
    Refresh,
    /// <summary>
    /// 关闭弹窗
    /// </summary>
    CloseDialog,
    /// <summary>
    /// 无
    /// </summary>
    None,
    /// <summary>
    /// 自定义（如执行脚本）
    /// </summary>
    Custom
}
