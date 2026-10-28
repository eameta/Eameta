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

using Ea.Customization;
using Ea.Data.Primitive;
using Ea.Meta;
using Ea.Security;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Xml;

namespace Ea.Authorization;

/// <summary>
/// 许可证
/// </summary>
public sealed class License
{
    /// <summary>
    /// 许可证最大长度（不能超过10M）
    /// </summary>
    public const int MAX_SIZE = 1024 * 1024 * 10;

    private DateTime dateOfExpiry;
    // 操作员上限数量
    private int loginNumber = Int32.MaxValue;

    /// <summary>
    /// 唯一标识
    /// </summary>
    public Comb Id
    {
        get;
        set;
    }

    /// <summary>
    /// 用户唯一标识
    /// </summary>
    public Comb UserId
    {
        get;
        set;
    }

    /// <summary>
    /// 用户名称
    /// </summary>
    public string UserName
    {
        get;
        set;
    }

    /// <summary>
    /// 供应商标识
    /// </summary>
    public Comb SupplierId
    {
        get;
        set;
    }

    /// <summary>
    /// 供应商名称
    /// </summary>
    public string SupplierName
    {
        get;
        set;
    }

    /// <summary>
    /// 发布日期
    /// </summary>
    public DateTime DateOfPublish
    {
        get;
        set;
    }

    /// <summary>
    /// 有效期
    /// </summary>
    public DateTime DateOfExpiry
    {
        get
        {
            if (NeverExpired)
            {
                return DateTimeType.Default.MaxValue;
            }
            return dateOfExpiry;
        }
        set { dateOfExpiry = value; }
    }

    /// <summary>
    /// 永不过期
    /// </summary>
    public bool NeverExpired
    {
        get;
        set;
    }

    /// <summary>
    /// 是否显示有效期限
    /// </summary>
    public bool IsShowDateOfExpiry
    {
        get;
        set;
    }

    /// <summary>
    /// 只读（控制新增、修改和删除操作）
    /// </summary>
    public bool ReadOnly
    {
        get;
        set;
    }

    /// <summary>
    /// 最大登录账号数量（Int32.Max表示不限制）
    /// </summary>
    public int LoginNumber
    {
        get { return loginNumber; }
        set { loginNumber = (value <= 0 ? Int32.MaxValue : value); }
    }

    /// <summary>
    /// 授权绑定方式
    /// </summary>
    public LicenseBindingType BindingType
    {
        get;
        set;
    }

    /// <summary>
    /// 机器标识（与硬件相关，如网卡）
    /// </summary>
    public string MachineCode
    {
        get;
        set;
    }

    /// <summary>
    /// 自定义等级
    /// </summary>
    public MetaModelSource DefiningLevel
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public Comb ProductId
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public int SubproductKey
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public License Clone()
    {
        License clone = new License();
        clone.LoadXml(ToXml());
        return clone;
    }

    /// <summary>
    /// 检查当前授权
    /// </summary>
    public void Check()
    {
        // 检查许可证的使用期限
        if (DateOfExpiry < DateTime.Now)
        {
            throw new LicenseException(String.Format("当前时间已超过许可证的使用期限：{0}。", DateOfExpiry.ToString("yyyy-MM-dd")));
        }

        // 许可证签发时间不能大于当前时间
        if (DateOfPublish > DateTime.Now)
        {
            throw new LicenseException("许可证错误#1，请检查操作系统的当前时间是否正确。");
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public string ToXml()
    {
        XmlDocument xmlDoc = new();
        xmlDoc.AppendChild(xmlDoc.CreateElement(nameof(License)));
        XmlElement root = xmlDoc.DocumentElement;

        XmlUtil.AddAttribute(root, nameof(Id), Id.ToString());
        XmlUtil.AddAttribute(root, nameof(UserId), UserId.ToString());
        XmlUtil.AddAttribute(root, nameof(UserName), UserName ?? String.Empty);
        XmlUtil.AddAttribute(root, nameof(SupplierId), SupplierId.ToString());
        XmlUtil.AddAttribute(root, nameof(SupplierName), SupplierName ?? String.Empty);
        XmlUtil.AddAttribute(root, nameof(DateOfPublish), Plain.Serialize(DateOfPublish));
        XmlUtil.AddAttribute(root, nameof(DateOfExpiry), Plain.Serialize(DateOfExpiry));
        XmlUtil.AddAttribute(root, nameof(NeverExpired), Plain.Serialize(NeverExpired));
        XmlUtil.AddAttribute(root, nameof(IsShowDateOfExpiry), Plain.Serialize(IsShowDateOfExpiry));
        XmlUtil.AddAttribute(root, nameof(ReadOnly), Plain.Serialize(ReadOnly));
        XmlUtil.AddAttribute(root, nameof(LoginNumber), Plain.Serialize(LoginNumber));
        XmlUtil.AddAttribute(root, nameof(BindingType), BindingType.ToString());
        XmlUtil.AddAttribute(root, nameof(MachineCode), MachineCode);
        XmlUtil.AddAttribute(root, nameof(DefiningLevel), DefiningLevel.ToString());
        XmlUtil.AddAttribute(root, nameof(ProductId), ProductId.ToString());
        XmlUtil.AddAttribute(root, nameof(SubproductKey), SubproductKey.ToString());

        return XmlUtil.Format(xmlDoc, 2);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="xml"></param>
    public void LoadXml(string xml)
    {
        ArgumentValidation.CheckNull(nameof(xml), xml);

        XmlDocument xmlDoc = new();
        xmlDoc.LoadXml(xml);
        XmlElement root = xmlDoc.DocumentElement;

        Id = Plain.DeserializeComb(XmlUtil.ReadAttr(root, nameof(Id)));
        UserId = Plain.DeserializeComb(XmlUtil.ReadAttr(root, nameof(UserId)));
        UserName = XmlUtil.ReadAttr(root, nameof(UserName));
        SupplierId = Plain.DeserializeComb(XmlUtil.ReadAttr(root, nameof(SupplierId)));
        SupplierName = XmlUtil.ReadAttr(root, nameof(SupplierName));
        DateOfPublish = Plain.DeserializeDateTime(XmlUtil.ReadAttr(root, nameof(DateOfPublish)));
        DateOfExpiry = Plain.DeserializeDateTime(XmlUtil.ReadAttr(root, nameof(DateOfExpiry)));
        NeverExpired = Plain.DeserializeBoolean(XmlUtil.ReadAttr(root, nameof(NeverExpired)));
        IsShowDateOfExpiry = Plain.DeserializeBoolean(XmlUtil.ReadAttr(root, nameof(IsShowDateOfExpiry)));
        ReadOnly = Plain.DeserializeBoolean(XmlUtil.ReadAttr(root, nameof(ReadOnly)));
        LoginNumber = Plain.DeserializeInt32(XmlUtil.ReadAttr(root, nameof(LoginNumber)));
        BindingType = Plain.DeserializeEnum<LicenseBindingType>(XmlUtil.ReadAttr(root, nameof(BindingType)));
        MachineCode = XmlUtil.ReadAttr(root, nameof(MachineCode));
        DefiningLevel = Plain.DeserializeEnum<MetaModelSource>(XmlUtil.ReadAttr(root, nameof(DefiningLevel)));
        ProductId = Plain.DeserializeComb(XmlUtil.ReadAttr(root, nameof(ProductId)));
        SubproductKey = Plain.DeserializeInt32(XmlUtil.ReadAttr(root, nameof(SubproductKey)));
    }

    #region 安装授权文件

    /// <summary>
    /// 安装授权文件，即保存XML格式的授权文件到运行时目录下，同时保存插件信息到运行时目录下。
    /// </summary>
    /// <param name="licenseXml"></param>
    /// <param name="relicenseXml"></param>
    /// <remarks>
    /// 保存前会验证签名，并根据授权文件内容决定是否需要卸载应用程序域。
    /// 这里只能提供通过内容直接保存的形式，因为签名信息无法通过反序列化得到。
    /// </remarks>
    /// <result>是否需要卸载应用程序域</result>
    public static bool Install(Kernel kernel, string licenseXml)
    {
        ArgumentValidation.CheckNull(nameof(licenseXml), licenseXml);

        Check(kernel, licenseXml, false);

        string fileName = kernel.Properties.License.OriginalFilePath;
        return Util.CompareFileAndWrite(fileName, licenseXml);
    }

    #endregion

    /// <summary>
    /// 检查传入的授权信息
    /// </summary>
    /// <param name="kernel"></param>
    /// <param name="xml"></param>
    /// <param name="silence"></param>
    /// <returns></returns>
    public static bool Check(Kernel kernel, string xml, bool silence)
    {
        ArgumentValidation.CheckNull(nameof(kernel), kernel);
        ArgumentValidation.CheckNull(nameof(xml), xml);

        try
        {
            ReadLicense(xml, kernel.Properties.License.PublicKey, true);
            return true;
        }
        catch
        {
            if (silence)
            {
                return false;
            }
            else
            {
                throw;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    public static MetaItem GetDefintionItem(IRunningContext runningContext)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        // 优先从客制化服务中获取，其次从系统定义中获取，最后从磁盘文件中获取。
        LicenseCustom licenseCustom;
        if (runningContext.Service<ICustomService>().TryGet<LicenseCustom>(runningContext, LicenseCustom.PATH, out licenseCustom))
        {

        }

        MetaItem metaItem;
        if (MetaUtil.TryGet(runningContext, LicenseCustom.PATH, out metaItem))
        {
            return metaItem;
        }

        throw new NotImplementedException();
    }

    #region 静态方法 - 序列化、反序列化

    /// <summary>
    /// 序列化为加密后的授权信息
    /// </summary>
    /// <param name="license"></param>
    /// <param name="privateKey"></param>
    /// <returns></returns>
    public static string Serialize(License license, string privateKey)
    {
        ArgumentValidation.CheckNull(nameof(license), license);
        ArgumentValidation.CheckNull(nameof(privateKey), privateKey);

        StringBuilder sb = new StringBuilder();
        string xml = license.ToXml();
        sb.Append(xml);
        sb.AppendLine();
        sb.AppendLine("<!--");
        sb.AppendLine(RsaCrypt.Sign(privateKey, Encoding.UTF8.GetBytes(CUtil.Join(ToLines(xml), string.Empty))));
        sb.Append("-->");
        return sb.ToString();
    }

    #endregion

    #region 静态方法 - 读取

    /// <summary>
    /// 读取全部行
    /// </summary>
    /// <param name="xml"></param>
    /// <returns></returns>
    private static List<string> ToLines(string xml)
    {
        List<string> lines = new List<string>();
        List<char> line = new List<char>();
        foreach (char chr in xml)
        {
            if (chr == '\r' || chr == '\n')
            {
                if (line.Count > 0)
                {
                    lines.Add(new string(line.ToArray()));
                    line.Clear();
                }
            }
            else
            {
                line.Add(chr);
            }
        }
        if (line.Count > 0)
        {
            lines.Add(new string(line.ToArray()));
        }

        return lines;
    }

    /// <summary>
    /// 读取授权内容
    /// </summary>
    /// <param name="xml"></param>
    /// <param name="publicKey"></param>
    /// <param name="verifySignature">验证签名</param>
    /// <returns></returns>
    public static License ReadLicense(string xml, string publicKey, bool verifySignature)
    {
        ArgumentValidation.CheckNull(nameof(xml), xml);
        ArgumentValidation.CheckNull(nameof(publicKey), publicKey);

        List<string> lines = ToLines(xml);

        if (lines.Count <= 3 || lines[lines.Count - 1] != "-->" || lines[lines.Count - 3] != "<!--")
        {
            throw new LicenseException("授权文件格式异常，无法读取签名信息。");
        }

        string signature = lines[lines.Count - 2];
        lines.RemoveRange(lines.Count - 3, 3);
        string data = CUtil.Join(lines, string.Empty);

        if (verifySignature)
        {
            if (!RsaCrypt.VerifySign(publicKey, Encoding.UTF8.GetBytes(data), signature))
            {
                throw new LicenseException("授权文件的签名信息未通过验证。");
            }
        }

        // 注意这里不能调用插件管理器上的Xml序列化器获取方法
        License license = new License();
        license.LoadXml(xml);
        return license;
    }

    #endregion
}
