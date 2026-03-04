using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Xml;
using Ea.Authorization;

namespace Ea.Authentication.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class LoginableSpecialization
    {
        private readonly AuthenticationConfiguration parent;
        private LoginableSpecializationItemCollection items;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="rootNode"></param>
        /// <param name="logger"></param>
        internal LoginableSpecialization(AuthenticationConfiguration parent, XmlNode rootNode, ILogger logger)
        {
            this.parent = parent;

            if (rootNode == null)
            {
                logger.Debug($"Not Found \"{nameof(LoginableSpecialization)}\" Node.");
                return;
            }

            XmlNodeList childNodeList = rootNode.SelectNodes($"{nameof(Items)}/{nameof(LoginableSpecializationItem)}");
            if (childNodeList == null)
            {
                logger.Debug($"Not Found Children Under \"{nameof(LoginableSpecialization)}\" Node.");
            }
            else
            {
                foreach (XmlNode childNode in childNodeList)
                {
                    Items.Add(new LoginableSpecializationItem(childNode, logger));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public LoginableSpecializationItemCollection Items
        {
            get { return items ??= new LoginableSpecializationItemCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parentNode"></param>
        internal void Serialize(IRunningContext runningContext, XmlNode parentNode)
        {
            XmlElement rootNode = XmlUtil.CreateChildElement(parentNode, nameof(LoginableSpecialization));
            Items.Serialize(runningContext, rootNode);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginableId"></param>
        /// <returns></returns>
        internal SystemRoles GetSystemRoles(Comb loginableId)
        {
            SystemRoles roles = SystemRoles.None;

            LoginableSpecializationItem item;
            if (Items.TryGet(loginableId, out item))
            {
                if (item.IsDesigners)
                {
                    roles |= SystemRoles.Designers;
                }
                if (item.IsSuperAdministrators)
                {
                    roles |= SystemRoles.SuperAdministrators;
                }
                if (item.IsAdministrators)
                {
                    roles |= SystemRoles.Administrators;
                }
            }

            return roles;
        }
    }
}
