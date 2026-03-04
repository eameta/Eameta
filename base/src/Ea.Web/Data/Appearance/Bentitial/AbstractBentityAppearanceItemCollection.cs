using System.Collections.Generic;
using Ea.Meta;

namespace Ea.Web.Data.Appearance.Bentitial
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBentityAppearanceItemCollection<T> : AbstractCombIdentifiedReorderableSecondaryMetaModelEnumerable<T> where T: ISecondaryMetaModel, ICombIdentified
    {
        private readonly IMetaModel ownerModel;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ownerModel"></param>
        protected AbstractBentityAppearanceItemCollection(IMetaModel ownerModel)
        {
            this.ownerModel = ownerModel;
        }

        /// <summary>
        /// 
        /// </summary>
        public IMetaModel OwnerModel
        {
            get { return ownerModel; }
        }

        /// <summary>
        /// 获取所有候选
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ICollection<T> GetAllCandidates(IRunningContext runningContext)
        {
            List<T> candidates = new List<T>();
            AddCandidates(runningContext, candidates);
            return candidates;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="candidates"></param>
        protected virtual void AddCandidates(IRunningContext runningContext, List<T> candidates)
        {
        }
    }
}
