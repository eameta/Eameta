using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.UI;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Child)]
    [XmlSerializable]
    [GuidAttribute("a0de7803-8474-463b-971c-d35739dc5fde")] //0378dea074843b46971cd35739dc5fde
    public sealed class MultiSiciteBfield : AbstractSimpleChildBfield
    {
        /// <summary>
        /// 引用单表字段名（在子表上）
        /// </summary>
        public string SiciteBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public SiciteBfield SiciteBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        public override void PostInitialize(IRunningContext runningContext, BentityConfigurator configurator)
        {
            base.PostInitialize(runningContext, configurator);

            SiciteBfield = ChildBentity.Fields.Get<SiciteBfield>(SiciteBfieldName);
        }
    }
}
