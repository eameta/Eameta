using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof (EntityField))]
    public sealed class EntityFieldCollection : EntityItemCollection<EntityField>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal EntityFieldCollection(Entity owner) : base(owner, false)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal bool CheckAggregation()
        {
            foreach (EntityField field in this)
            {
                if (field.HasAggregation)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        protected override void OnBeforeAdding(EntityField item)
        {
            item.Index = Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        protected override void OnRemoved(EntityField item)
        {
            int index = 0;
            foreach(EntityField field in this)
            {
                field.Index = index++;
            }
        }
    }
}