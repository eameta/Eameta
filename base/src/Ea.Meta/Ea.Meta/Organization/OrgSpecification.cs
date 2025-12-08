using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Xml;

namespace Ea.Organization
{
    /// <summary>
    /// 
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("9cd77403-2fec-4429-ade8-a15a3a363eee")] //0374d79cec2f2944ade8a15a3a363eee
    public sealed class OrgSpecification: AbstractSingletonMetaModel
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        internal const string META_PATH = "Org";

        public const string PROPERTY_FROM_CITE = "FromCite";
        public const string PROPERTY_FROM_CITE_NAME = "FromCiteName";
        public const string PROPERTY_TO_CITE = "ToCite";
        public const string PROPERTY_TO_CITE_NAME = "ToCiteName";

        private string entityName;
        private string fromCiteName;
        private string toCiteName;
        private OrgBelongingCollection belongings;

        private Entity entity;
        private EntityBicite fromCite;
        private EntityBicite toCite;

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
        public string FromCiteName
        {
            get { return fromCiteName; }
            set { fromCiteName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string ToCiteName
        {
            get { return toCiteName; }
            set { toCiteName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Entity Entity
        {
            get { return entity; }
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityBicite FromCite
        {
            get { return fromCite; }
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityBicite ToCite
        {
            get { return toCite; }
        }

        /// <summary>
        /// 
        /// </summary>
        public OrgBelongingCollection Belongings
        {
            get { return belongings ?? (belongings = new OrgBelongingCollection()); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return META_PATH;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (String.IsNullOrEmpty(EntityName))
            {
                IsEmpty = true;
                return;
            }

            entity = runningContext.Service<IEntityService>().Get(EntityName);
            fromCite = entity.Bicites[FromCiteName];
            toCite = entity.Bicites[ToCiteName];
            foreach (OrgBelonging belonging in Belongings)
            {
                belonging.Initialize(runningContext);
            }
        }
    }
}
