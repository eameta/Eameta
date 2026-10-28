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

using Ea.Authorization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Deployment
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ApplicationSpRelatedDataTableCollection : IEnumerable<ApplicationSpRelatedDataTable>
    {
        readonly Dictionary<string, ApplicationSpRelatedDataTable> dictionary = new Dictionary<string, ApplicationSpRelatedDataTable>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="relatedDataTable"></param>
        internal void Add(ApplicationSpRelatedDataTable relatedDataTable)
        {
            dictionary.Add(relatedDataTable.Bentity.EntityName, relatedDataTable);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        internal bool Contains(string entityName)
        {
            return dictionary.ContainsKey(entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        internal bool Remove(string entityName)
        {
            return dictionary.Remove(entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<ApplicationSpRelatedDataTable> GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
