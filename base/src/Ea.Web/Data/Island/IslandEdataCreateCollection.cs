using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(IslandEdataCreate))]
    public sealed class IslandEdataCreateCollection : IEnumerable<IslandEdataCreate>, IXmlEnumerable
    {
        private readonly List<IslandEdataCreate> list = new List<IslandEdataCreate>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            Add((IslandEdataCreate)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="edataCreate"></param>
        public void Add(IslandEdataCreate edataCreate)
        {
            ArgumentValidation.CheckNull("edataModify", edataCreate);
            list.Add(edataCreate);
        }

        /// <summary>
        /// Returns an enumerator that iterates through the collection.
        /// </summary>
        /// <returns>
        /// A <see cref="T:System.Collections.Generic.IEnumerator`1"/> that can be used to iterate through the collection.
        /// </returns>
        /// <filterpriority>1</filterpriority>
        public IEnumerator<IslandEdataCreate> GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// Returns an enumerator that iterates through a collection.
        /// </summary>
        /// <returns>
        /// An <see cref="T:System.Collections.IEnumerator"/> object that can be used to iterate through the collection.
        /// </returns>
        /// <filterpriority>2</filterpriority>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        void IXmlEnumerable.Add(object item)
        {
            Add((IslandEdataCreate) item);
        }
    }
}
