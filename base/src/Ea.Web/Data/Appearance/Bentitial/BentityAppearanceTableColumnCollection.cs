using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Xml;

namespace Ea.Web.Data.Appearance.Bentitial
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(BentityAppearanceTableColumn), true)]
    public sealed class BentityAppearanceTableColumnCollection : AbstractBentityAppearanceItemCollection<BentityAppearanceTableColumn>
    {
        private readonly BentityAppearanceTable owner;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal BentityAppearanceTableColumnCollection(BentityAppearanceTable owner): base(owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityAppearanceTable Owner
        {
            get { return owner; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        protected override void OnAdded(BentityAppearanceTableColumn item)
        {
            base.OnAdded(item);
            item.Parent = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="candidates"></param>
        protected override void AddCandidates(IRunningContext runningContext, List<BentityAppearanceTableColumn> candidates)
        {
            foreach(Bfield bfield in Owner.Parent.Bentity.Fields)
            {
                if (Contains(bfield))
                {
                    continue;
                }
                candidates.Add(new BentityAppearanceTableBfieldColumn(bfield));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public bool Contains(Bfield bfield)
        {
            foreach (BentityAppearanceTableColumn column in this)
            {
                BentityAppearanceTableBfieldColumn bfieldColumn = column as BentityAppearanceTableBfieldColumn;
                if (bfieldColumn != null && bfieldColumn.BfieldName == bfield.Name)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
