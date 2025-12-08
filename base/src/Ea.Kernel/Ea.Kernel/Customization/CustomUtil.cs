using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Customization
{
    /// <summary>
    /// 
    /// </summary>
    public static class CustomUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="custom"></param>
        /// <returns></returns>
        public static bool TryGet<T>(IRunningContext runningContext, out T custom) where T: Custom, new()
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Service<ICustomService>().TryGet(runningContext, null, out custom);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="relativePath"></param>
        /// <param name="custom"></param>
        /// <returns></returns>
        public static bool TryGet<T>(IRunningContext runningContext, string relativePath, out T custom) where T : Custom, new()
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Service<ICustomService>().TryGet(runningContext, relativePath, out custom);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="relativePath"></param>
        /// <returns></returns>
        public static string Combine(string basePath, string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
            {
                return basePath;
            }
            return MetaUtil.Combine(basePath, relativePath);
        }
    }
}
