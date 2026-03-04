using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Background.Tasking
{
    /// <summary>
    /// 后台任务查询
    /// </summary>
    public static class BgTaskInquiry
    {
        /// <summary>
        /// 获取指定标识的后台任务
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskType"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static BgTask Get(IRunningContext runningContext, Type taskType, Comb id)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(id), id);

            BgTaskBentitySpec spec = BentitySpec.Get<BgTaskBentitySpec>(runningContext);
            Edata data = Inquiry.Get(runningContext, spec.EntityName, id);

            BgTask bgTask = runningContext.Kernel.CreateInstance<BgTask>(taskType);

            bgTask.Load(runningContext, data);
            return bgTask;
        }

        /// <summary>
        /// 获取指定标识的后台任务
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static BgTask Get(IRunningContext runningContext, Comb id)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(id), id);

            BgTaskBentitySpec spec = BentitySpec.Get<BgTaskBentitySpec>(runningContext);
            Edata data = Inquiry.Get(runningContext, spec.EntityName, id);

            string xml = data.GetString(spec.SerializationBfield.EntityFieldName);
            BgTask bgTask = (BgTask)XmlUtil.Deserialize(runningContext.Kernel, xml);

            bgTask.Id = data.Id;
            bgTask.Comment = data.GetString(spec.CommentBfield.EntityFieldName);
            bgTask.Load(runningContext, data);
            return bgTask;
        }

    }
}
