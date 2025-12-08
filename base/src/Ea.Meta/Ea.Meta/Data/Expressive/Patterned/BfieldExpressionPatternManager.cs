using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;
using Ea.Globalization;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class BfieldExpressionPatternManager
    {
        private readonly List<IBfieldExpressionPattern> patterns = new List<IBfieldExpressionPattern>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private BfieldExpressionPatternManager(Kernel kernel)
        {
            foreach(IExpressionPattern pattern in ExpressionPatternManager.GetInstance(kernel).Patterns)
            {
                IBfieldExpressionPattern bfieldExpressionPattern = pattern as IBfieldExpressionPattern;
                if (bfieldExpressionPattern != null)
                {
                    patterns.Add(bfieldExpressionPattern);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public List<Duality<IBfieldExpressionPattern, Expression>> Match(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, Bfield bfield)
        {
            List<Duality<IBfieldExpressionPattern, Expression>> results = new List<Duality<IBfieldExpressionPattern, Expression>>();
            foreach(IBfieldExpressionPattern bfieldExpressionPattern in patterns)
            {
                Expression template;
                if (bfieldExpressionPattern.Match(runningContext, resource, sourcePrefix, joinPrefix, bfield, out template))
                {
                    results.Add(new Duality<IBfieldExpressionPattern, Expression>(bfieldExpressionPattern, template));
                }
            }
            ResourceManager rm = runningContext.Kernel.Resource;
            results.Sort((d1, d2) => String.Compare( rm.GetString(d1.One.GetType()), rm.GetString(d2.One.GetType())));
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static BfieldExpressionPatternManager GetInstance(Kernel kernel)
        {
            ArgumentValidation.CheckNull("kernel", kernel);
            return kernel.ObjectPool.GetSingleton<BfieldExpressionPatternManager>(delegate { return new BfieldExpressionPatternManager(kernel); });
        }
    }
}
