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

using Ea.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Aggregative
{
    /// <summary>
    /// 
    /// </summary>
    static class EdataAggregateHash
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="fields"></param>
        /// <returns></returns>
        internal static string Calculate(ICollection<Edata> sources, IList<EntityField> fields)
        {
            List<Edata> sortedSources = new List<Edata>(sources);
            if (sortedSources.Count > 0 && sortedSources[0].Entity.HasIdField)
            {
                sortedSources.Sort((data1, data2) => Comparer<Comb>.Default.Compare(data1.Id, data2.Id));
            }

            if (fields == null || fields.Count == 0)
            {
                // 全表Hash
                Hasher hasher = new Hasher(HashType.Md5);
                foreach (Edata source in sortedSources)
                {
                    hasher.Write(source.Hash);
                }
                hasher.End();
                return hasher.GetHash(BinaryFormatType.Base64UrlSafe);
            }
            else
            {
                Hasher hasher = new Hasher(HashType.Md5);
                foreach (Edata source in sortedSources)
                {
                    foreach(EntityField field in fields)
                    {
                        hasher.Write(source[field].ToString());
                        hasher.Write("\n");
                    }
                    hasher.Write("\n");
                }
                hasher.End();
                return hasher.GetHash(BinaryFormatType.Base64UrlSafe);
            }

        }
    }
}
