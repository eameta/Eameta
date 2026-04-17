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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication.Hmac;

/// <summary>
/// HMAC（Hash-based Message Authentication Code，基于哈希的消息认证码）是一种用于验证消息完整性和身份认证的密码学机制。
/// 在 API 安全中，HMAC 常被用作一种高安全级别的身份验证方式，尤其适用于服务间通信、金融系统、云平台 API（如 AWS、阿里云）等对安全性要求极高的场景。
/// </summary>
public static class HmacUtil
{
    /// <summary>
    /// 
    /// </summary>
    public const long TIMESTAMP_RANGE = 300000;
}
