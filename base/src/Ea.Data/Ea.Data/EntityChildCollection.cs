using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof (EntityChild))]
    public sealed class EntityChildCollection : EntityItemCollection<EntityChild>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal EntityChildCollection(Entity owner) : base(owner, false)
        {
        }
    }
}