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
using System.IO;
using System.Text;

namespace Ea.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    sealed class FileMoveCommand: AbstractUndoableCommand
    {
        private readonly string @from;
        private readonly string to;
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        public FileMoveCommand(string @from, string to)
        {
            this.@from = @from;
            this.to = to;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            File.Move(@from, to);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Undo()
        {
            File.Move(to, @from);
        }
    }
}
