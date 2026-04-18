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
using System.Threading;

namespace Ea.Data.Citing
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CiteRequirementCollection: IEnumerable<CiteRequirement>
    {
        private readonly bool resortByHits;
        private readonly int resortFrequency;

        private List<CiteRequirement> list = new List<CiteRequirement>();
        private int hits;
        private int latestResortHits;

        /// <summary>
        /// 
        /// </summary>
        public CiteRequirementCollection()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resortByHits"></param>
        /// <param name="resortFrequency"></param>
        public CiteRequirementCollection(bool resortByHits, int resortFrequency)
        {
            this.resortByHits = resortByHits;
            this.resortFrequency = resortFrequency;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return list.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="requirement"></param>
        internal void InternalAdd(CiteRequirement requirement)
        {
            list.Add(requirement);
        }

        /// <summary>
        /// 
        /// </summary>
        internal void Hits()
        {
            hits++;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<CiteRequirement> IEnumerable<CiteRequirement>.GetEnumerator()
        {
            return EnsureResortedByHits().GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return EnsureResortedByHits().GetEnumerator();
        }

        /// <summary>
        /// 确保已经按命中数重排序
        /// </summary>
        /// <returns></returns>
        internal List<CiteRequirement> EnsureResortedByHits()
        {
            List<CiteRequirement> results = list;

            if(!resortByHits)
            {
                return results;
            }

            if (hits - latestResortHits > resortFrequency)
            {
                return results;
            }

            List<CiteRequirement> sorting = new List<CiteRequirement>(results);
            sorting.Sort(delegate(CiteRequirement requirement1, CiteRequirement requirement2)
                                 {
                                     return Comparer<int>.Default.Compare(requirement1.Hits, requirement2.Hits);
                                 });
            latestResortHits = hits;
            return Interlocked.Exchange(ref list, sorting);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="indent"></param>
        internal void Inspect(StringBuilder builder, string indent)
        {
            foreach(CiteRequirement requirement in this)
            {
                builder.Append(indent).Append(requirement.CiteBfield.GetFullName()).AppendFormat(" ({0})", requirement.Require).AppendLine();
            }
        }
    }
}
