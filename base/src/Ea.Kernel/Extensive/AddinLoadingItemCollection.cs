using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Ea;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public sealed class AddinLoadingItemCollection : IEnumerable<AddinLoadingItem>
    {
        private readonly Dictionary<Comb, AddinLoadingItem> dictionary = new Dictionary<Comb, AddinLoadingItem>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add( AddinLoadingItem item )
        {
            ArgumentValidation.CheckNull( "item", item );
            dictionary.Add( item.Id, item );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addinId"></param>
        public void Remove( Comb addinId )
        {
            dictionary.Remove( addinId );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addinId"></param>
        /// <returns></returns>
        public bool Contains( Comb addinId )
        {
            return dictionary.ContainsKey( addinId );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<AddinLoadingItem> IEnumerable<AddinLoadingItem>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
