using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Acting
{
    /// <summary>
    /// 动作执行序列（分为多个阶段）
    /// </summary>
    [TypeAbbreviation(nameof(ActSequence))]
    public sealed class ActSequence
    {
        private readonly List<IAct> beforeMain = new List<IAct>();
        private readonly List<IAct> main = new List<IAct>();
        private readonly List<IAct> afterMain = new List<IAct>();

        /// <summary>
        /// 
        /// </summary>
        public IList<IAct> BeforeMain
        {
            get { return beforeMain.AsReadOnly(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<IAct> Main
        {
            get { return main.AsReadOnly(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<IAct> AfterMain
        {
            get { return afterMain.AsReadOnly(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="act"></param>
        /// <param name="stage"></param>
        public void Add(IAct act, ActSequenceStage stage)
        {
            ArgumentValidation.CheckNull("act", act);
            switch (stage)
            {
                case ActSequenceStage.Main:
                    main.Add(act);
                    break;

                case ActSequenceStage.AfterMain:
                    afterMain.Add(act);
                    break;

                case ActSequenceStage.BeforeMain:
                    beforeMain.Add(act);
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Execute(IRunningContext runningContext)
        {
            beforeMain.ForEach(act => act.Execute(runningContext));
            main.ForEach(act => act.Execute(runningContext));
            afterMain.ForEach(act => act.Execute(runningContext));
        }
    }
}
