using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Captcha
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CaptchaManager
    {
        ICaptchaProvider provider;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        private CaptchaManager(IRunningContext runningContext)
        {
            provider = new BlockPuzzleCaptchaProvider();
            ((BlockPuzzleCaptchaProvider)provider).Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICaptchaProvider GetProvider()
        {
            return provider;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static CaptchaManager GetInstance(IRunningContext runningContext)
        {
            return runningContext.Kernel.ObjectPool.GetSingleton<CaptchaManager>(delegate () { return new CaptchaManager(runningContext); });
        }
    }
}
