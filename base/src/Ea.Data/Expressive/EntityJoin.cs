using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c4b98303-9f8d-478b-9373-7eb445825dba")] //0383b9c48d9f8b4793737eb445825dba
    public sealed class EntityJoin : SecondaryMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public EntityJoins Parent
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override IMetaModel ParentModel => Parent;

        /// <summary>
        /// 
        /// </summary>
        public string JoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinSequence JoinSequence
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            JoinSequence = JoinSequence.Parse(runningContext, Parent.EntityName, JoinPrefix);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return new SecondaryMetaModelPathSegment(nameof(EntityJoins.Items), JoinPrefix);
        }
    }
}
