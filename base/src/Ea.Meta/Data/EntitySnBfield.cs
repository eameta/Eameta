using System;
using System.Runtime.InteropServices;
using Ea.Data.Primitive;
using Ea.UI;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Other)]
    [ViewCreation(typeof(Int32Type))]
    [XmlSerializable]
    [GuidAttribute("96d77403-c16c-4138-93f5-6b2f3153cf87")] //0374d7966cc1384193f56b2f3153cf87
    public sealed class EntitySnBfield : AbstractInt32Bfield
    {
        /// <summary>
        /// 
        /// </summary>
        public EntitySnBfield()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="entityFieldName"></param>
        public EntitySnBfield(string name, string entityFieldName)
        {
            Name = name;
            EntityFieldName = entityFieldName;
        }

        /// <summary>
        /// 
        /// </summary>
        public override TextAlign DefaultTextAlign
        {
            get { return TextAlign.Center; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, object value, string formatString)
        {
            int sn = (int)value;
            if (sn == 0)
            {
                return string.Empty;
            }
            try
            {
                return runningContext.Service<IBentityService>().Get(sn).DisplayName.Get(runningContext);
            }
            catch(Exception ex)
            {
                return ex.Message;
            }
        }
    }
}