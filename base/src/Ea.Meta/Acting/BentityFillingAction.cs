using System;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Expressive;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Acting
{
    /// <summary>
    /// 
    /// </summary>
    [UsualMetaModel]
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("b6d57403-94d8-419d-b1e9-46ac5e7c133a")] //0374d5b6d8949d41b1e946ac5e7c133a
    public sealed class BentityFillingAction : Action
    {
        private BentityFillingActionFilling filling;

        /// <summary>
        /// 
        /// </summary>
        public string TargetSourcePrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityFillingActionFilling Filling
        {
            get { return filling ??= new() { Parent = this }; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                filling = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity TargetBentity
        {
            get;
            private set;
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeSelf(IRunningContext runningContext)
        {
            base.InitializeSelf(runningContext);

            TargetBentity = ExpressionResource.GetBySourcePrefix(TargetSourcePrefix).GetSpec<Bentity>();
            Filling.EnsureInitialized(runningContext);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        protected override void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (!Filling.IsEmpty)
            {
                Filling.Fill(runningContext, expressionContext);
            }
        }
    }
}