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

using Ea.Data;
using Ea.Meta;
using Ea.Xml;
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
    [XmlEnumerable(typeof(ApplicationSpInitialDataTable))]
    public sealed class ApplicationSpInitialDataTableCollection: IEnumerable<ApplicationSpInitialDataTable>, IXmlEnumerable, ISecondaryMetaModelEnumerable
    {
        private readonly Dictionary<string, ApplicationSpInitialDataTable> dictionary = new Dictionary<string, ApplicationSpInitialDataTable>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="propertyName"></param>
        public ApplicationSpInitialDataTableCollection(ApplicationSpInitialDataSet parent, string propertyName)
        {
            Parent = parent;
            PropertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public ApplicationSpInitialDataSet Parent
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public string PropertyName
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="table"></param>
        public void Add(ApplicationSpInitialDataTable table)
        {
            ArgumentValidation.CheckNull(nameof(table), table);
            table.Container = this;
            dictionary.Add(table.EntityName, table);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((ApplicationSpInitialDataTable)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public bool Contains(string entityName)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            return dictionary.ContainsKey(entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        /// <returns></returns>
        internal bool IsExclude(Bfield bfield)
        {
            if (dictionary.TryGetValue(bfield.Parent.EntityName, out ApplicationSpInitialDataTable initialDataTable))
            {
                return initialDataTable.ContainsExcludeBfield(bfield.Name);
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            foreach(ApplicationSpInitialDataTable table in dictionary.Values)
            {
                table.Initialize(runningContext);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<ApplicationSpInitialDataTable> GetEnumerator()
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
        {
            return dictionary[index];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        void ISecondaryMetaModelEnumerable.Remove(string index)
        {
            dictionary.Remove(index);
        }
    }
}
