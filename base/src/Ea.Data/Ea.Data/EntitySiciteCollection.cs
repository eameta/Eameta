using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof (EntitySicite))]
    public sealed class EntitySiciteCollection : EntityItemCollection<EntitySicite>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal EntitySiciteCollection(Entity owner) : base(owner, false)
        {
        }
    }
}