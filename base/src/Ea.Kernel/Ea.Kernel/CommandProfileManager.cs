using System;
using System.Collections.Generic;
using System.Text;
using Ea.Concurrent;
using Ea.Properties;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CommandProfileManager
    {
        private readonly Dictionary<Type, LazyInitializedObject<CommandProfile>> dictionary = new Dictionary<Type, LazyInitializedObject<CommandProfile>>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        internal CommandProfileManager(Kernel kernel)
        {
            foreach (Type commandType in kernel.Extension.ConcreteClass(typeof(ICommand)).Types)
            {
                dictionary.Add(commandType, new LazyInitializedObject<CommandProfile>(new CommandProfileCreator(commandType).Create));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="commandType"></param>
        /// <returns></returns>
        public CommandProfile Get(Type commandType)
        {
            ArgumentValidation.CheckNull("commandType", commandType);

            if (commandType.IsGenericType || commandType.IsGenericTypeDefinition)
            {
                return CommandProfile.Empty;
            }

            LazyInitializedObject<CommandProfile> lazy;
            try
            {
                lazy = dictionary[commandType];
            }
            catch(KeyNotFoundException ex)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_CommandProfileManager_NotFound, commandType), ex);
            }

            return lazy.GetInstance();
        }

        #region 私有类 - 命令剖析创建器，用于延迟初始化命令剖析

        /// <summary>
        /// c
        /// </summary>
        private sealed class CommandProfileCreator
        {
            private readonly Type type;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="type"></param>
            public CommandProfileCreator(Type type)
            {
                this.type = type;
            }

            public CommandProfile Create()
            {
                return new CommandProfile(type);
            }
        }

        #endregion
    }
}
