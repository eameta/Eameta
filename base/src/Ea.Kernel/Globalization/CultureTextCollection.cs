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
using System.Globalization;
using System.Text;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CultureTextCollection: IEnumerable<CultureText>
    {
        private readonly Dictionary<CultureInfo, CultureText> dictionary = new Dictionary<CultureInfo,CultureText>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cultureText"></param>
        public void Set(CultureText cultureText)
        {
            ArgumentValidation.CheckNull(nameof(cultureText), cultureText);
            dictionary[cultureText.Culture] = cultureText;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="culture"></param>
        /// <param name="cultureText"></param>
        /// <returns></returns>
        public bool TryGet(CultureInfo culture, out CultureText cultureText)
        {
            ArgumentValidation.CheckNull(nameof(culture), culture);
            return dictionary.TryGetValue(culture, out cultureText);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<CultureText> IEnumerable<CultureText>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
