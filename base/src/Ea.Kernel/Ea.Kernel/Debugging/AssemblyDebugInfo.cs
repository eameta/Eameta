using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Debugging
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class AssemblyDebugInfo
    {
        private readonly string sourceDirectory;
        private readonly string rootNamespace;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourceDirectory"></param>
        /// <param name="rootNamespace"></param>
        public AssemblyDebugInfo(string sourceDirectory, string rootNamespace)
        {
            this.sourceDirectory = sourceDirectory;
            this.rootNamespace = rootNamespace;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SourceDirectory
        {
            get { return sourceDirectory; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string RootNamespace
        {
            get { return rootNamespace; }
        }
    }
}
