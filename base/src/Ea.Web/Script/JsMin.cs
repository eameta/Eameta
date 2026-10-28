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

using Ea.Text;
using NUglify;
using ReverseMarkdown.Converters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

/* Originally written in 'C', this code has been converted to the C# language.
 * The author's copyright message is reproduced below.
 * All modifications from the original to C# are placed in the public domain.
 */

/* jsmin.c
    2007-05-22

Copyright (c) 2002 Douglas Crockford  (www.crockford.com)

Permission is hereby granted, free of charge, to any person obtaining a copy of
this software and associated documentation files (the "Software"), to deal in
the Software without restriction, including without limitation the rights to
use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies
of the Software, and to permit persons to whom the Software is furnished to do
so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

The Software shall be used for Good, not Evil.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

namespace Ea.Web.Script;

/// <summary>
/// Javascript压缩器
/// </summary>
sealed class JsMin
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="uncompressed"></param>
    /// <returns></returns>
    public static string Minify(string uncompressed)
    {
        var result = Uglify.Js(uncompressed, new NUglify.JavaScript.CodeSettings
        {
            MinifyCode = false,
            RemoveUnneededCode = false,
            LocalRenaming = NUglify.JavaScript.LocalRenaming.KeepAll,

            // 输出格式
            OutputMode = OutputMode.MultipleLines,
            Indent = string.Empty,
            PreserveImportantComments = false,

            TermSemicolons = true,
            CollapseToLiteral = true,
            EvalTreatment = NUglify.JavaScript.EvalTreatment.MakeAllSafe,
            BlocksStartOnSameLine = BlockStart.SameLine,
        });

        if (result.HasErrors)
        {
            // 如果uglify失败，则使用简单的压缩方法
            return uncompressed;
        }
        else
        {
            return result.Code;
        }
    }
}