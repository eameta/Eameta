using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof (EntityIntCite))]
    public sealed class EntityIntCiteCollection : EntityItemCollection<EntityIntCite>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal EntityIntCiteCollection(Entity owner) : base(owner, false)
        {
        }
    }
}