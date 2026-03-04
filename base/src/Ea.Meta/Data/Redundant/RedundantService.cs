using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Redundant
{
    /// <summary>
    /// 冗余模型支持服务
    /// </summary>
    [Service(typeof(RedundantService), typeof(IEntityService), typeof(IBentityService))]
    sealed class RedundantService: AbstractService
    {
        private Dictionary<string, RedundantSubscribing> subscribings;

        /// <summary>
        /// 
        /// </summary>
        public ICollection<RedundantSubscribing> Subscribings
        {
            get => subscribings.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            base.OnStart(runningContext);

            subscribings = new Dictionary<string, RedundantSubscribing>();
            foreach(Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
            {
                foreach(AbstractNativeBfield bfield in bentity.GetFields<AbstractNativeBfield>())
                {
                    if (bfield.IsRedundant)
                    {
                        string bfieldFullName = bfield.GetFullName();
                        RedundantSubscribing subscribing;
                        if (subscribings.TryGetValue(bfieldFullName, out subscribing))
                        {
                            subscribing.Add(bfield);
                        }
                        else
                        {
                            subscribings.Add(bfieldFullName, new RedundantSubscribing(bfield));
                        }
                    }
                }
            }

            foreach(RedundantSubscribing subscribing in subscribings.Values)
            {
                subscribing.Initialize();
            }
        }
    }
}
