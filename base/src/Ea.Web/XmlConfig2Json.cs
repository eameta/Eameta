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

using Ea.Authentication;
using Ea.Extensive;
using Ea.FileStoring;
using Ea.Logging;
using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml;

namespace Ea.Web;

/// <summary>
/// 转换xml格式的config文件为appsettings.json
/// </summary>
public static class XmlConfig2Json
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="xmlPath"></param>
    /// <param name="jsonOutputPath"></param>
    public static void Migrate(string xmlPath, string jsonOutputPath)
    {
        if (!File.Exists(xmlPath) || File.Exists(jsonOutputPath))
            return; // 已有json则不再转换

        // 读取旧XML
        var xmlDoc = new XmlDocument();
        xmlDoc.Load(xmlPath);

        JsonObject rootJson = new JsonObject();

        ConvertEa((XmlElement)xmlDoc.DocumentElement.SelectSingleNode("Ea"), rootJson);
        ConvertEaData((XmlElement)xmlDoc.DocumentElement.SelectSingleNode("Ea.Data"), rootJson);
        ConvertEaFileStoring((XmlElement)xmlDoc.DocumentElement.SelectSingleNode("Ea.FileStoring"), rootJson);
        ConvertEaWeb((XmlElement)xmlDoc.DocumentElement.SelectSingleNode("Ea.Web"), rootJson);

        // 输出格式化JSON
        File.WriteAllText(jsonOutputPath, JsonSerializer.Serialize(rootJson, Program.CreateJsonSerializerOptions()));
        // 备份旧xml，避免丢失配置
        File.Move(xmlPath, $"{xmlPath}.bak_{DateTime.Now:yyyyMMddHHmmss}");
    }

    #region 转换节点Ea

    /// <summary>
    /// 转换Ea节点
    /// </summary>
    /// <param name="xmlRoot"></param>
    /// <param name="jsonContainer"></param>
    private static void ConvertEa(XmlElement xmlRoot, JsonObject jsonContainer)
    {
        var jsonEa = new JsonObject();
        jsonContainer.Add("Ea", jsonEa);

        jsonEa.Add(nameof(EaConfigurationSection.Debug), JsonValue.Create(XmlUtil.ReadAttrBoolean(xmlRoot, nameof(EaConfigurationSection.Debug), false)));
        jsonEa.Add(nameof(EaConfigurationSection.SkipMetaError), JsonValue.Create(XmlUtil.ReadAttrBoolean(xmlRoot, nameof(EaConfigurationSection.SkipMetaError), false)));
        jsonEa.Add(nameof(EaConfigurationSection.Beta), JsonValue.Create(XmlUtil.ReadAttrBoolean(xmlRoot, nameof(EaConfigurationSection.Beta), false)));
        jsonEa.Add(nameof(EaConfigurationSection.Designable), JsonValue.Create(XmlUtil.ReadAttrBoolean(xmlRoot, nameof(EaConfigurationSection.Designable), false)));
        jsonEa.Add(nameof(EaConfigurationSection.Comment), JsonValue.Create(XmlUtil.ReadAttr(xmlRoot, nameof(EaConfigurationSection.Comment), string.Empty)));

        jsonEa.Add(nameof(EaConfigurationSection.RunDirectory), JsonValue.Create(XmlUtil.ReadAttrByPath(xmlRoot, "RunDirectory/@Value", EaConfigurationSection.RUN_DIRECTORY)));

        var jsonAddinSources = new JsonArray();
        jsonEa.Add(nameof(EaConfigurationSection.AddinSources), jsonAddinSources);
        foreach(XmlNode xmlAddinSource in xmlRoot.SelectNodes("AddinSources/AddinSource"))
        {
            var jsonAddinSource = new JsonObject();
            jsonAddinSource[nameof(AddinSourceProperty.Directory)] = JsonValue.Create(XmlUtil.ReadAttr(xmlAddinSource, "Directory"));
            jsonAddinSources.Add(jsonAddinSource);
        }

        string logFactory = XmlUtil.ReadAttrByPath(xmlRoot, "Log/@Factory", null);
        if (!string.IsNullOrEmpty(logFactory))
        {
            var jsonLog = new JsonObject();
            jsonLog[nameof(LogProperties.Factory)] = JsonValue.Create(logFactory);
            jsonEa.Add(nameof(EaConfigurationSection.Log), jsonLog);
        }

        string publisherId = XmlUtil.ReadAttrByPath(xmlRoot, "Publisher/@Id", EaPublisherProperties.DEFAULT_ID);
        var jsonPublisher = new JsonObject();
        jsonPublisher[nameof(EaPublisherProperties.Id)] = JsonValue.Create(publisherId);
        jsonEa.Add(nameof(EaConfigurationSection.Publisher), jsonPublisher);

        XmlNode xmlAuthentication = xmlRoot.SelectSingleNode("Authentication");
        if (xmlAuthentication != null)
        {
            var jsonAuthentication = new JsonObject();
            jsonEa.Add(nameof(EaConfigurationSection.Authentication), jsonAuthentication);

            string diagnosisAccessCode = XmlUtil.ReadAttr(xmlAuthentication, "DiagnosisAccessCode");
            jsonAuthentication[nameof(AuthenticationProperties.DiagnosisAccessCode)] = JsonValue.Create(diagnosisAccessCode);

            var jsonDiagnosisAccesses = new JsonArray();
            jsonAuthentication.Add(nameof(AuthenticationProperties.DiagnosisAccesses), jsonDiagnosisAccesses);
            foreach (XmlNode xmlDiagnosisAccess in xmlAuthentication.SelectNodes("DiagnosisAccesses/DiagnosisAccess"))
            {
                string ip = XmlUtil.ReadAttr(xmlDiagnosisAccess, "Ip");
                if (string.IsNullOrEmpty(ip))
                {
                    continue;
                }

                var jsonDiagnosisAccess = new JsonObject();
                jsonDiagnosisAccesses.Add(jsonDiagnosisAccess);
                jsonDiagnosisAccess[nameof(DiagnosisAccess.Ip)] = JsonValue.Create(ip);

                string comment = XmlUtil.ReadAttr(xmlDiagnosisAccess, "Comment");
                if (!string.IsNullOrEmpty(comment))
                {
                    jsonDiagnosisAccess[nameof(DiagnosisAccess.Comment)] = JsonValue.Create(comment);
                }

                string creatingAt = XmlUtil.ReadAttr(xmlDiagnosisAccess, "CreatingAt");
                if (!string.IsNullOrEmpty(creatingAt))
                {
                    jsonDiagnosisAccess[nameof(DiagnosisAccess.CreatingAt)] = creatingAt;
                }
            }
        }

    }

    #endregion

    #region 转换节点Ea.Data

    /// <summary>
    /// 转换节点Ea.Data
    /// </summary>
    /// <param name="xmlRoot"></param>
    /// <param name="jsonContainer"></param>
    private static void ConvertEaData(XmlElement xmlRoot, JsonObject jsonContainer)
    {
        var jsonEaData = new JsonObject();
        jsonContainer.Add("Ea.Data", jsonEaData);

        jsonEaData.Add(nameof(DataConfigurationSection.Type), JsonValue.Create(XmlUtil.ReadAttr(xmlRoot, "Type", "MsSql")));
        jsonEaData.Add(nameof(DataConfigurationSection.SkipSchemaSynchronization),
            JsonValue.Create(XmlUtil.ReadAttrBoolean(xmlRoot, nameof(DataConfigurationSection.SkipSchemaSynchronization), false)));

        XmlNode xmlConnectionString = xmlRoot.SelectSingleNode("ConnectionString");
        bool isPlain = XmlUtil.ReadAttrBoolean(xmlConnectionString, "IsPlain", true);
        
        var jsonConnectionString = new JsonObject();
        jsonEaData.Add(nameof(DataConfigurationSection.ConnectionString), jsonConnectionString);
        jsonConnectionString[nameof(DatabaseConnectionString.IsPlain)] = JsonValue.Create(isPlain);

        string plain = XmlUtil.ReadElementInnerText(xmlConnectionString, "Plain");
        jsonConnectionString[nameof(DatabaseConnectionString.Plain)] = JsonValue.Create(plain ?? string.Empty);

        string _protected = XmlUtil.ReadElementInnerText(xmlConnectionString, "Protected");
        jsonConnectionString[nameof(DatabaseConnectionString.Protected)] = JsonValue.Create(_protected ?? string.Empty);

        string iv = XmlUtil.ReadElementInnerText(xmlConnectionString, "Iv");
        jsonConnectionString[nameof(DatabaseConnectionString.Iv)] = JsonValue.Create(iv ?? string.Empty);

        /*
        string debug = XmlUtil.ReadElementInnerText(xmlConnectionString, "Debug");
        jsonConnectionString[nameof(DatabaseConnectionString.Debug)] = JsonValue.Create(debug ?? string.Empty);*/
    }

    #endregion

    #region 转换节点Ea.FileStoring

    /// <summary>
    /// 转换节点Ea.Data
    /// </summary>
    /// <param name="xmlRoot"></param>
    /// <param name="jsonContainer"></param>
    private static void ConvertEaFileStoring(XmlElement xmlRoot, JsonObject jsonContainer)
    {
        var jsonEaFileStoring = new JsonObject();
        jsonContainer.Add("Ea.FileStoring", jsonEaFileStoring);

        jsonEaFileStoring.Add(nameof(FileStoringConfigurationSection.Directory),
            JsonValue.Create(XmlUtil.ReadAttr(xmlRoot, "Directory", FileStoringConfigurationSection.DEFAULT_DIRECTORY)));
    }

    #endregion

    #region 转换节点Ea.Web

    /// <summary>
    /// 转换节点Ea.Data
    /// </summary>
    /// <param name="xmlRoot"></param>
    /// <param name="jsonContainer"></param>
    private static void ConvertEaWeb(XmlElement xmlRoot, JsonObject jsonContainer)
    {
        var jsonEaWeb = new JsonObject();
        jsonContainer.Add("Ea.Web", jsonEaWeb);

        jsonEaWeb.Add(nameof(WebConfigurationSection.DebugResource),
            JsonValue.Create(XmlUtil.ReadAttrBoolean(xmlRoot, "DebugResource", false)));

        jsonEaWeb.Add(nameof(WebConfigurationSection.StaticResource),
            JsonValue.Create(XmlUtil.ReadAttrBoolean(xmlRoot, "StaticResource", true)));
    }

    #endregion
}
