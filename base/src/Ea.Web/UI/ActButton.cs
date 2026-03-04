using System;
using System.Runtime.InteropServices;
using Ea.Acting;
using Ea.Data;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 动作按钮，提交时执行从上下文收集的动作序列
    /// </summary>
    [XmlSerializable]
    [Children]
    [GuidAttribute("ecd46f03-9a2f-43ff-94ca-7970a77bb2a8")] //036fd4ec2f9aff4394ca7970a77bb2a8
    [HtmlTag(HtmlTag.Button)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Button))]
    public class ActButton : HtmlButton
    {
        /// <summary>
        /// 
        /// </summary>
        public ActButton()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        protected ActButton(DataResourceCreatingType dataResourceCreatingType): base(dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual bool CollectEnable
        {
            get => true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventArgument"></param>
        /// <param name="actSequence"></param>
        protected virtual void OnActSequenceExecuting(string eventArgument, ActSequence actSequence)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual string GetTranscatComment()
        {
            return $"执行{GetString(GetType())}提交：{GetDesigningDisplayName(RunningContext)}。";
        }

        /// <summary>
        /// 回发事件处理后调用
        /// </summary>
        /// <param name="eventArgument"></param>
        protected override void OnPostBackEventRaised(string eventArgument)
        {
            if (CollectEnable)
            {
                Collect();
            }
            ActSequence actSequence = DataContext.Get<ActSequence>();
            OnActSequenceExecuting(eventArgument, actSequence);
            Transact(GetTranscatComment(), trc =>
            {
                actSequence.Execute(trc);
            });
            DirtyDataContext<ActSequence>();
        }
    }
}
