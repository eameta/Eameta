using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Individual
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class IndividualitySetCommand: AbstractCommand
    {
        private readonly Individuality individuality;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="individuality"></param>
        public IndividualitySetCommand(Individuality individuality)
        {
#if DEBUG
            Debug.AssertIsNotNull(individuality);
#endif
            this.individuality = individuality;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            Service<IIndividualityService>().Save(RunningContext, individuality);
        }
    }
}
