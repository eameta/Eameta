// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using Ea.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;

namespace Ea.Web.Iconic
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IIconService))]
    sealed class IconService: AbstractService, IIconService
    {
        private Dictionary<IconKey, Icon> dictionary;
        private ICollection<string> groups;
        private string hash;

        /// <summary>
        /// 获取图标
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public Icon Get(IconKey key)
        {
            return dictionary[key];
        }

        /// <summary>
        /// 尝试获取图标
        /// </summary>
        /// <param name="key"></param>
        /// <param name="icon"></param>
        /// <returns></returns>
        public bool TryGet(IconKey key, out Icon icon)
        {
            return dictionary.TryGetValue(key, out icon);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<Icon> GetAll()
        {
            return dictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<string> GetGroups()
        {
            return groups;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Hash
        {
            get => hash;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupName"></param>
        /// <returns></returns>
        public ICollection<Icon> GetIcons(string groupName)
        {
            List<Icon> icons = new List<Icon>();
            foreach(Icon icon in dictionary.Values)
            {
                IconKey key = icon.Key;
                if (key.Group == groupName)
                {
                    icons.Add(icon);
                }
            }
            return icons;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;

            dictionary = new Dictionary<IconKey, Icon>();
            List<string> groupList = new List<string>();

            Hasher hasher = new Hasher(HashType.Md5);

            LoadGroup("bootstrap-icons", groupList, hasher);

            // 载入枚举型图标
            foreach (Type enumType in EnumIconTypeRegister.GetInstance(kernel).Types)
            {
                groupList.Add(Plain.Serialize(enumType));
                foreach (object item in Enum.GetValues(enumType))
                {
                    EnumIcon svg = new EnumIcon(item);
                    dictionary.Add(svg.Key, svg);
                    hasher.Write(svg.Content);
                }
            }

            LoadGroup("octicons", groupList, hasher);
            LoadGroupFromDir("ionicons", groupList, hasher);
            LoadGroupFromDir("feather", groupList, hasher);

            groups = groupList.AsReadOnly();
            hasher.End();
            hash = hasher.GetHash(BinaryFormatType.ZBase32);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupName"></param>
        /// <param name="groupList"></param>
        /// <param name="hasher"></param>
        private void LoadGroup(string groupName, List<string> groupList, Hasher hasher)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(GetType().Assembly.GetManifestResourceStream("Ea.Web.Iconic." + groupName + ".svg"));

            groupList.Add(groupName);
            foreach (XmlNode symbolNode in xmlDoc.DocumentElement.ChildNodes)
            {
                string id = symbolNode.Attributes["id"].Value;
                SymbolIconKey key = new SymbolIconKey(id, groupName);
                string xml = symbolNode.OuterXml.Trim();
                // 掐头<symbol 去尾</symbol>
                xml = "<svg " + xml.Substring(8, xml.Length - 17) + "</svg>";
                SymbolIcon svg = new SymbolIcon(key, xml);
                dictionary.Add(key, svg);
                hasher.Write(svg.Content);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupName"></param>
        /// <param name="groupList"></param>
        /// <param name="hasher"></param>
        private void LoadGroupFromDir(string groupName, List<string> groupList, Hasher hasher)
        {
            groupList.Add(groupName);

            string prefix = $"Ea.Web.Iconic.{groupName}.";
            foreach (string resourceName in GetType().Assembly.GetManifestResourceNames())
            {
                if (!resourceName.StartsWith(prefix))
                {
                    continue;
                }

                string fileName = resourceName.Substring(prefix.Length);
                string id = Path.GetFileNameWithoutExtension(fileName);
                SymbolIconKey key = new SymbolIconKey(id, groupName);
                string xml = Encoding.UTF8.GetString(Util.ReadAllBytes(GetType().Assembly.GetManifestResourceStream(resourceName)));
                SymbolIcon svg = new SymbolIcon(key, xml);
                dictionary.Add(key, svg);
                hasher.Write(svg.Content);
            }
        }
    }
}
