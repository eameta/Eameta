using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("b5109703-79c4-4961-8840-4fd679a77905")] //039710b5c479614988404fd679a77905
    public sealed class CustomFunArg : SecondaryMetaModel
    {
        private string name;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public CustomFun Parent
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
        public string Name
        {
            get => name;
            set
            {
                // 仅能赋一次非空值
                if (name == null)
                {
                    name = value;
                }
            }
        }

        /// <summary>
        /// 数据类型
        /// </summary>
        public Type DataNetType
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal object GetSample(IRunningContext runningContext)
        {
            if (DataNetType == typeof(string))
            {
                return null;
            }
            else if (!DataNetType.IsValueType)
            {
                return null;
            }

            return Activator.CreateInstance(DataNetType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            if (string.IsNullOrEmpty(ModelComment))
            {
                return Name;
            }
            return $"{ModelComment} {Name}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            if (Name == null)
            {
                throw new ArgumentNullException(nameof(Name));
            }
            return new SecondaryMetaModelPathSegment(nameof(CustomFun.Args), Name);
        }
    }
}
