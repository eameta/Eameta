using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Concurrent
{
    /// <summary>
    /// 延迟初始化对象
    /// </summary>
    public sealed class LazyInitializedObject<T> where T:class
    {
        private T instance;
        private readonly Func<T> simpleHandler;
        private readonly Func<Kernel, T> kernelHandler;
        private readonly Func<IRunningContext, T> runningContextHandler;

        /// <summary>
        /// 延迟初始化对象
        /// </summary>
        /// <param name="simpleHandler"></param>
        public LazyInitializedObject(Func<T> simpleHandler)
        {
            ArgumentValidation.CheckNull(nameof(simpleHandler), simpleHandler);
            this.simpleHandler = simpleHandler;
        }

        /// <summary>
        /// 延迟初始化对象
        /// </summary>
        /// <param name="kernelHandler"></param>
        public LazyInitializedObject(Func<Kernel, T> kernelHandler)
        {
            ArgumentValidation.CheckNull(nameof(kernelHandler), kernelHandler);
            this.kernelHandler = kernelHandler;
        }

        /// <summary>
        /// 延迟初始化对象
        /// </summary>
        /// <param name="runningContextHandler"></param>
        public LazyInitializedObject(Func<IRunningContext, T> runningContextHandler)
        {
            ArgumentValidation.CheckNull(nameof(runningContextHandler), runningContextHandler);
            this.runningContextHandler = runningContextHandler;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public T GetInstance()
        {
            return ConcurrentInitializer<T>.EnsureInitialized(ref instance, simpleHandler);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public T GetInstance(Kernel kernel)
        {
            return ConcurrentInitializer<T>.EnsureInitialized<Kernel>(ref instance, kernelHandler, kernel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public T GetInstance(IRunningContext runningContext)
        {
            return ConcurrentInitializer<T>.EnsureInitialized<IRunningContext>(ref instance, runningContextHandler, runningContext);
        }
    }
}
