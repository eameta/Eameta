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
