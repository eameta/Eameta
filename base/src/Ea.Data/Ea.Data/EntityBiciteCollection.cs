using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof (EntityBicite))]
    public sealed class EntityBiciteCollection : EntityItemCollection<EntityBicite>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal EntityBiciteCollection(Entity owner) : base(owner, false)
        {
        }
    }
}