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

namespace Antlr.Runtime.Misc
{
    using System.Text.RegularExpressions;

#if PORTABLE
    using System;
#endif

    internal static class RegexOptionsHelper
    {
        public static readonly RegexOptions Compiled;

        static RegexOptionsHelper()
        {
#if !PORTABLE
            Compiled = RegexOptions.Compiled;
#else
            if (!Enum.TryParse("Compiled", out Compiled))
                Compiled = RegexOptions.None;
#endif
        }
    }
}
