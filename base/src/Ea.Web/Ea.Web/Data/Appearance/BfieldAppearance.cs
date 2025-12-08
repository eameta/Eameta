using Ea.Data;
using Ea.Web.Appearance;
using Ea.Web.Data.Appearance.Bentitial;

namespace Ea.Web.Data.Appearance
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BfieldAppearance<T> : BfieldAppearance where T : Bfield
    {
        /// <summary>
        /// 
        /// </summary>
        protected BfieldAppearance()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        protected BfieldAppearance(T bfield): base(bfield)
        {
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public abstract class BfieldAppearance: PrimaryMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH = WebUtil.META_PATH_SEGMENT_WEB
                                                  + MetaUtil.PATH_SEPARATOR + BentityAppearance.META_PATH_ROOT
                                                  + MetaUtil.PATH_SEPARATOR + "Bfield";

        private string entityName;
        private string bfieldName;

        private Bfield bfield;

        /// <summary>
        /// 
        /// </summary>
        protected BfieldAppearance()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        protected BfieldAppearance(Bfield bfield)
        {
            entityName = bfield.Parent.EntityName;
            bfieldName = bfield.Name;
            this.bfield = bfield;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get { return entityName; }
            set { entityName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string BfieldName
        {
            get { return bfieldName; }
            set { bfieldName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Bfield Bfield
        {
            get { return bfield; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            bfield = runningContext.Service<IBentityService>().Get(EntityName).Get(BfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH, EntityName, BfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static string GetMetaPathRoot(string entityName)
        {
            return MetaUtil.Combine(META_PATH, entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        internal static BfieldAppearance Get(IRunningContext runningContext, Bfield bfield)
        {
            return runningContext.Service<IBfieldAppearanceService>().Get(bfield.Parent.EntityName, bfield.Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <param name="bfieldAppearance"></param>
        /// <returns></returns>
        internal static bool TryGet(IRunningContext runningContext, Bfield bfield, out BfieldAppearance bfieldAppearance)
        {
            return runningContext.Service<IBfieldAppearanceService>().TryGet(bfield.Parent.EntityName, bfield.Name, out bfieldAppearance);
        }
    }
}
