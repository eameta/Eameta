using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Data.Command;
using Ea.Web.UI;

namespace Ea.Web.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DataGlobalCorrectorButton : HtmlButton
    {
        private readonly string entityName;
        private readonly IDataGlobalCorrector globalCorrector;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="globalCorrector"></param>
        public DataGlobalCorrectorButton(string entityName, IDataGlobalCorrector globalCorrector)
        {
            this.entityName = entityName;
            this.globalCorrector = globalCorrector;
            FollowupAction = ButtonFollowupAction.Reload;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (!globalCorrector.IsMatch(RunningContext, entityName))
            {
                Visible = false;
                return;
            }

            Argument = Kernel.Plain.Serialize(new DualityString(entityName, Kernel.GetTypeId(globalCorrector.GetType()).ToString()));
            SetContent(GetString(globalCorrector.GetType()));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventArgument"></param>
        protected override void OnPostBackEventRaised(string eventArgument)
        {
            base.OnPostBackEventRaised(eventArgument);

            DualityString args = Kernel.Plain.Deserialize<DualityString>(eventArgument);
            string entityName = args.One;
            IDataGlobalCorrector corrector = DataGlobalCorrectorManager.GetInstance(Kernel).Get(Plain.DeserializeComb(args.Two));

            if (!corrector.IsMatch(RunningContext, entityName))
            {
                return;
            }

            Transact($"执行数据修正：{GetString(corrector.GetType())}。", trc => corrector.Correct(trc, entityName));
        }
    }
}
