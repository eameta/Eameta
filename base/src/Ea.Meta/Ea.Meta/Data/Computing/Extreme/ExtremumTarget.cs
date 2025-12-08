using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Computing.Extreme
{
    /// <summary>
    /// 数值偏移目标模型
    /// </summary>
    public sealed class ExtremumTarget : BentityComputingTarget<ExtremumComputing>
    {
        private EntityFieldBits targetFieldBits;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        public ExtremumTarget(string targetEntityName) : base(targetEntityName)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityFieldBits TargetFieldBits
        {
            get { return targetFieldBits; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeImpl(IRunningContext runningContext)
        {
            base.InitializeImpl(runningContext);

            targetFieldBits = new EntityFieldBits(runningContext.Service<IEntityService>().Get(TargetEntityName));

            foreach(ExtremumComputing computing in Computings)
            {
                foreach(ExtremumItem offsetItem in computing.Items)
                {
                    targetFieldBits.Set(offsetItem.TargetBfield.EntityField, true);
                }
            }

            targetFieldBits = targetFieldBits.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public void Recompute(IRunningContext runningContext, Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(data), data);

            // 清空重算涉及到的所有字段
            foreach(EntityField targetField in targetFieldBits.GetFields())
            {
                data[targetField.Index] = targetField.DataType.DefaultValue;
            }

            // 逐一调用偏移
            foreach(ExtremumComputing computing in Computings)
            {
                try
                {
                    computing.Recompute(runningContext, data, Comb.Empty);
                }
                catch (Exception ex)
                {
                    throw new EaException(String.Format("调用极值计算模型“{0}”定位目标数据时发生异常。", computing.GetDesigningDisplayName(runningContext)), ex);
                }
            }
        }
    }
}
