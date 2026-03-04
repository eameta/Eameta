using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    sealed class JavascriptNamedObjectFinder
    {
        private readonly List<IJavascriptConstantProvider> addinConsts = new List<IJavascriptConstantProvider>();
        private readonly List<IJavascriptConstantProvider> metaConsts = new List<IJavascriptConstantProvider>();
        private readonly List<IJavascriptConstantProvider> dataConsts = new List<IJavascriptConstantProvider>();
        private readonly List<IJavascriptLangProvider> addinLangs = new List<IJavascriptLangProvider>();
        private readonly List<IJavascriptLangProvider> metaLangs = new List<IJavascriptLangProvider>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private JavascriptNamedObjectFinder(Kernel kernel)
        {
            foreach (IJavascriptNamedObjectProvider namedObject in kernel.Extension.CreateInstances<IJavascriptNamedObjectProvider>(AddinTypes.Web))
            {
                IJavascriptConstantProvider constant = namedObject as IJavascriptConstantProvider;
                if (constant != null)
                {
                    if (constant is IJavascriptAddinConstantProvider)
                    {
                        addinConsts.Add(constant);
                    }
                    else if (constant is IJavascriptMetaConstantProvider)
                    {
                        metaConsts.Add(constant);
                    }
                }

                IJavascriptLangProvider language = namedObject as IJavascriptLangProvider;
                if (language != null)
                {
                    if (language is IJavascriptAddinLangProvider)
                    {
                        addinLangs.Add(language);
                    }
                    else if (language is IJavascriptMetaLangProvider)
                    {
                        metaLangs.Add(language);
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IList<IJavascriptConstantProvider> GetAddins()
        {
            return addinConsts.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IList<IJavascriptConstantProvider> GetMetas()
        {
            return metaConsts.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IList<IJavascriptConstantProvider> GetDatas()
        {
            return dataConsts.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IList<IJavascriptLangProvider> GetAddinLangs()
        {
            return addinLangs.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IList<IJavascriptLangProvider> GetMetaLangs()
        {
            return metaLangs.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal static JavascriptNamedObjectFinder GetFinder(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<JavascriptNamedObjectFinder>(delegate { return new JavascriptNamedObjectFinder(kernel); });
        }
    }
}
