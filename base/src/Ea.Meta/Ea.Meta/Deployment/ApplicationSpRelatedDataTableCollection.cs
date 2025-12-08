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
