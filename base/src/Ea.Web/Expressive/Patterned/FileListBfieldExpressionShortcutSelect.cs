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
using System.Text;
using Ea.Data;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 附件列表字段的右表达式快捷选择
    /// </summary>
    /// <remarks>
    /// 附件列表字段存的就是附件数量（整型），右值仍按整型处理：直接值、整数输入框、字段变量。
    /// </remarks>
    sealed class FileListBfieldExpressionShortcutSelect : AbstractInt32BfieldExpressionShortcutSelect<AbstractFileListBfield>
    {
    }
}
