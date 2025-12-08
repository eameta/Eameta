using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SecondaryMetaModelDependantCollection: IEnumerable<SecondaryMetaModelDependant>
    {
        private readonly PrimaryMetaModelDependant owner;
        private readonly Dictionary<ISecondaryMetaModel, SecondaryMetaModelDependant> dictionary = new Dictionary<ISecondaryMetaModel, SecondaryMetaModelDependant>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal SecondaryMetaModelDependantCollection(PrimaryMetaModelDependant owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public PrimaryMetaModelDependant Owner
        {
            get { return owner; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dependant"></param>
        public void Add(SecondaryMetaModelDependant dependant)
        {
            ArgumentValidation.CheckNull("dependant", dependant);
            InnerAdd(dependant);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dependant"></param>
        private void InnerAdd(SecondaryMetaModelDependant dependant)
        {
            dictionary.Add(dependant.Model, dependant);
            if (owner.Level < dependant.Level)
            {
                owner.Level = dependant.Level;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="source"></param>
        internal void InternalMerge(SecondaryMetaModelDependantCollection source)
        {
            foreach(SecondaryMetaModelDependant secondary in source)
            {
                SecondaryMetaModelDependant existed;
                if (dictionary.TryGetValue(secondary.Model, out existed))
                {
                    if (existed.Level < secondary.Level)
                    {
                        existed.Level = secondary.Level;
                    }
                }
                else
                {
                    InnerAdd(secondary);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<SecondaryMetaModelDependant> IEnumerable<SecondaryMetaModelDependant>.GetEnumerator()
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
