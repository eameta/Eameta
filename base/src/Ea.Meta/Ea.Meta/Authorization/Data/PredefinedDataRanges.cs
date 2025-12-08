using Ea.Data;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authorization.Data
{
    /// <summary>
    /// 预定义数据范围组
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a5789203-eb14-479f-87f5-f771346d2d2c")] //039278a514eb9f4787f5f771346d2d2c
    public sealed class PredefinedDataRanges: PrimaryMetaModelWithCombIdentified, IDataRangeParent
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string META_PATH_ROOT = @"Authorization\Data\PredefinedRange";

        EitherDataRangeCollection dataRanges;

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity Bentity
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Module Module
        {
            get => Bentity?.Module;
        }

        /// <summary>
        /// 
        /// </summary>
        public EitherDataRangeCollection DataRanges
        {
            get { return dataRanges ??= new EitherDataRangeCollection(this); }
        }

        #region 模型方法

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, EntityName, Plain.Serialize(Id));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return ModelComment ?? base.InnerGetDesigningDisplayName(runningContext);
        }

        #endregion

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            Bentity = runningContext.Service<IBentityService>().Get(EntityName);
            DataRanges.Initialize(runningContext);
        }

        #endregion
    }
}
