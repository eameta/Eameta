using Ea.Meta;

namespace Ea
{
    /// <summary>
    /// 从属元模型
    /// </summary>
    public interface ISecondaryMetaModel : IMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        SecondaryMetaModelPathSegment PathSegment { get; }
    }
}