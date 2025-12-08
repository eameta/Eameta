using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Individual
{
    /// <summary>
    /// 
    /// </summary>
    public interface IIndividualityService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="userKey"></param>
        /// <param name="target"></param>
        /// <param name="individuality"></param>
        /// <returns></returns>
        bool TryGet<T>(IRunningContext runningContext, DataKey userKey, string target, out T individuality) where T : Individuality, new();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="individuality"></param>
        void Save(IRunningContext runningContext, Individuality individuality);
    }
}
