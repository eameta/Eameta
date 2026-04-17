using System;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBfieldResponderExtension<TM, TF>: WebFormResponderExtension<TM>, IEntityResponderExtension
        where TM: AbstractDesignablePageControl where TF: Bfield
    {
        private string entityName;
        private string bfieldName;

        private TF bfield;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractBfieldResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="bfield"></param>
        /// <param name="responderId"></param>
        protected AbstractBfieldResponderExtension(Kernel kernel, TF bfield, Comb responderId): base(kernel, responderId)
        {
            EntityName = bfield.Parent.EntityName;
            BfieldName = bfield.Name;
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
        [XmlIgnore]
        public TF Bfield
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
            EnsureBfield(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override Module GetDefaultModule(IRunningContext runningContext)
        {
            EnsureBfield(runningContext);
            return Bfield != null ? Bfield.Parent.Module : base.GetDefaultModule(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        private void EnsureBfield(IRunningContext runningContext)
        {
            if (bfield == null)
            {
                bfield = runningContext.Service<IBentityService>().Get(EntityName).Fields.Get<TF>(BfieldName);
            }
        }
    }
}