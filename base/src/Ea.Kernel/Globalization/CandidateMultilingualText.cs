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

namespace Ea.Globalization
{
    /// <summary>
    /// 候选型多语言文本
    /// </summary>
    public sealed class CandidateMultilingualText: MultilingualText
    {
        private List<MultilingualText> candidates;

        /// <summary>
        /// 加入候选文本，后加入的排在前面
        /// </summary>
        /// <param name="candidate"></param>
        /// <returns></returns>
        public CandidateMultilingualText AddCandidate(MultilingualText candidate)
        {
            ArgumentValidation.CheckNull("candidate", candidate);
            (candidates ?? (candidates = new List<MultilingualText>())).Insert(0, candidate);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        protected override string InnerGet(IRunningContext runningContext, CultureInfo culture)
        {
            if (candidates == null || candidates.Count == 0)
            {
                return null;
            }

            foreach (MultilingualText candidate in candidates)
            {
                string result;
                if ((result = candidate.Get(runningContext, culture)) != null)
                {
                    return result;
                }
            }
            return null;
        }
    }
}
