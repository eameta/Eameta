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
using Ea.Data.Expressive;
using Ea.Data.Expressive.Patterned;
using Ea.Expressive;
using Ea.Extensive;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 附件列表字段的表达式模板编辑
    /// </summary>
    /// <remarks>
    /// 附件列表字段（<see cref="AbstractFileListBfield"/>）派生自整型字段，但
    /// <see cref="AbstractInt32BfieldExpressionPattern{TF}"/> 的泛型实参是 <see cref="AbstractFileListBfield"/>，
    /// 与 <see cref="Int32BfieldExpressionPattternEdit"/> 的泛型实参 <see cref="AbstractInt32Bfield"/> 是不同实例，
    /// 泛型不可协变，因此不能复用整型的编辑控件，必须按同一泛型实例单独声明。
    /// </remarks>
    [Product(typeof(FileListBfieldExpressionPattern))]
    sealed class FileListBfieldExpressionPattternEdit : AbstractInt32BfieldExpressionPattternEdit<AbstractFileListBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override AbstractFieldBfieldExpressionShortcutSelect<AbstractFileListBfield> CreateShortcutSelect()
        {
            return new FileListBfieldExpressionShortcutSelect();
        }
    }
}
