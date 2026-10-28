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

using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Web;
using Ea.Net;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class HtmlWriter : TextWriter
    {
        #region 静态注册

        private static readonly TagInformation[] tagNameLookupArray;
        private static readonly Hashtable tagKeyLookupTable;
        private static readonly AttributeInformation[] attributeNameLookupArray;
        private static readonly Hashtable attributeKeyLookupTable;
        private static readonly Hashtable styleAttributeKeyLookupTable;
        private static readonly StyleAttributeInformation[] styleAttributeNameLookupArray;


        /// <summary>
        /// 
        /// </summary>
        static HtmlWriter()
        {
            tagKeyLookupTable = new Hashtable( 0x68 );
            tagNameLookupArray = new TagInformation[0x68];
            RegisterTag( string.Empty, HtmlTag.Unknown, TagType.Other );
            RegisterTag( "a", HtmlTag.A, TagType.Inline );
            RegisterTag( "acronym", HtmlTag.Acronym, TagType.Inline );
            RegisterTag( "address", HtmlTag.Address, TagType.Other );
            RegisterTag( "area", HtmlTag.Area, TagType.NonClosing );
            RegisterTag( "b", HtmlTag.B, TagType.Inline );
            RegisterTag( "base", HtmlTag.Base, TagType.NonClosing );
            RegisterTag( "basefont", HtmlTag.Basefont, TagType.NonClosing );
            RegisterTag( "bdo", HtmlTag.Bdo, TagType.Inline );
            RegisterTag( "bgsound", HtmlTag.Bgsound, TagType.NonClosing );
            RegisterTag( "big", HtmlTag.Big, TagType.Inline );
            RegisterTag( "blockquote", HtmlTag.Blockquote, TagType.Other );
            RegisterTag( "body", HtmlTag.Body, TagType.Other );
            RegisterTag( "br", HtmlTag.Br, TagType.Other );
            RegisterTag( "button", HtmlTag.Button, TagType.Inline );
            RegisterTag( "caption", HtmlTag.Caption, TagType.Other );
            RegisterTag( "center", HtmlTag.Center, TagType.Other );
            RegisterTag( "cite", HtmlTag.Cite, TagType.Inline );
            RegisterTag( "code", HtmlTag.Code, TagType.Inline );
            RegisterTag( "col", HtmlTag.Col, TagType.NonClosing );
            RegisterTag( "colgroup", HtmlTag.Colgroup, TagType.Other );
            RegisterTag( "del", HtmlTag.Del, TagType.Inline );
            RegisterTag( "dd", HtmlTag.Dd, TagType.Inline );
            RegisterTag( "dfn", HtmlTag.Dfn, TagType.Inline );
            RegisterTag( "dir", HtmlTag.Dir, TagType.Other );
            RegisterTag( "div", HtmlTag.Div, TagType.Other );
            RegisterTag( "dl", HtmlTag.Dl, TagType.Other );
            RegisterTag( "dt", HtmlTag.Dt, TagType.Inline );
            RegisterTag( "em", HtmlTag.Em, TagType.Inline );
            RegisterTag( "embed", HtmlTag.Embed, TagType.NonClosing );
            RegisterTag( "figure", HtmlTag.Figure, TagType.Other);
            RegisterTag( "figcaption", HtmlTag.Figcaption, TagType.Other);
            RegisterTag( "fieldset", HtmlTag.Fieldset, TagType.Other);
            RegisterTag( "font", HtmlTag.Font, TagType.Inline );
            RegisterTag( "footer", HtmlTag.Footer, TagType.Other);
            RegisterTag( "form", HtmlTag.Form, TagType.Other );
            RegisterTag( "frame", HtmlTag.Frame, TagType.NonClosing );
            RegisterTag( "frameset", HtmlTag.Frameset, TagType.Other );
            RegisterTag( "h1", HtmlTag.H1, TagType.Other );
            RegisterTag( "h2", HtmlTag.H2, TagType.Other );
            RegisterTag( "h3", HtmlTag.H3, TagType.Other );
            RegisterTag( "h4", HtmlTag.H4, TagType.Other );
            RegisterTag( "h5", HtmlTag.H5, TagType.Other );
            RegisterTag( "h6", HtmlTag.H6, TagType.Other );
            RegisterTag( "head", HtmlTag.Head, TagType.Other );
            RegisterTag("header", HtmlTag.Header, TagType.Other);
            RegisterTag( "hr", HtmlTag.Hr, TagType.NonClosing );
            RegisterTag( "html", HtmlTag.Html, TagType.Other );
            RegisterTag( "i", HtmlTag.I, TagType.Inline );
            RegisterTag( "iframe", HtmlTag.Iframe, TagType.Other );
            RegisterTag( "img", HtmlTag.Img, TagType.NonClosing );
            RegisterTag( "input", HtmlTag.Input, TagType.NonClosing );
            RegisterTag( "ins", HtmlTag.Ins, TagType.Inline );
            RegisterTag( "isindex", HtmlTag.Isindex, TagType.NonClosing );
            RegisterTag( "kbd", HtmlTag.Kbd, TagType.Inline );
            RegisterTag( "label", HtmlTag.Label, TagType.Inline );
            RegisterTag( "legend", HtmlTag.Legend, TagType.Other );
            RegisterTag( "li", HtmlTag.Li, TagType.Inline );
            RegisterTag( "link", HtmlTag.Link, TagType.NonClosing );
            RegisterTag( "main", HtmlTag.Main, TagType.Other);
            RegisterTag( "map", HtmlTag.Map, TagType.Other );
            RegisterTag( "marquee", HtmlTag.Marquee, TagType.Other );
            RegisterTag( "menu", HtmlTag.Menu, TagType.Other );
            RegisterTag( "meta", HtmlTag.Meta, TagType.NonClosing );
            RegisterTag( "nav", HtmlTag.Nav, TagType.Other);
            RegisterTag( "nobr", HtmlTag.Nobr, TagType.Inline);
            RegisterTag( "noframes", HtmlTag.Noframes, TagType.Other );
            RegisterTag( "noscript", HtmlTag.Noscript, TagType.Other );
            RegisterTag( "object", HtmlTag.Object, TagType.Other );
            RegisterTag( "ol", HtmlTag.Ol, TagType.Other );
            RegisterTag( "option", HtmlTag.Option, TagType.Other );
            RegisterTag( "p", HtmlTag.P, TagType.Inline );
            RegisterTag( "param", HtmlTag.Param, TagType.Other );
            RegisterTag( "pre", HtmlTag.Pre, TagType.Other );
            RegisterTag( "ruby", HtmlTag.Ruby, TagType.Other );
            RegisterTag( "rt", HtmlTag.Rt, TagType.Other );
            RegisterTag( "q", HtmlTag.Q, TagType.Inline );
            RegisterTag( "s", HtmlTag.S, TagType.Inline );
            RegisterTag( "samp", HtmlTag.Samp, TagType.Inline );
            RegisterTag( "script", HtmlTag.Script, TagType.Other );
            RegisterTag( "section", HtmlTag.Section, TagType.Other);
            RegisterTag( "select", HtmlTag.Select, TagType.Other );
            RegisterTag( "small", HtmlTag.Small, TagType.Other );
            RegisterTag( "span", HtmlTag.Span, TagType.Inline );
            RegisterTag( "strike", HtmlTag.Strike, TagType.Inline );
            RegisterTag( "strong", HtmlTag.Strong, TagType.Inline );
            RegisterTag( "style", HtmlTag.Style, TagType.Other );
            RegisterTag( "sub", HtmlTag.Sub, TagType.Inline );
            RegisterTag( "sup", HtmlTag.Sup, TagType.Inline );
            RegisterTag( "table", HtmlTag.Table, TagType.Other );
            RegisterTag( "tbody", HtmlTag.Tbody, TagType.Other );
            RegisterTag( "td", HtmlTag.Td, TagType.Inline );
            RegisterTag( "textarea", HtmlTag.Textarea, TagType.Inline );
            RegisterTag( "tfoot", HtmlTag.Tfoot, TagType.Other );
            RegisterTag( "th", HtmlTag.Th, TagType.Inline );
            RegisterTag( "thead", HtmlTag.Thead, TagType.Other );
            RegisterTag( "title", HtmlTag.Title, TagType.Other );
            RegisterTag( "tr", HtmlTag.Tr, TagType.Other );
            RegisterTag( "tt", HtmlTag.Tt, TagType.Inline );
            RegisterTag( "u", HtmlTag.U, TagType.Inline );
            RegisterTag( "ul", HtmlTag.Ul, TagType.Other );
            RegisterTag( "var", HtmlTag.Var, TagType.Inline );
            RegisterTag("video", HtmlTag.Video, TagType.Other);
            RegisterTag("wbr", HtmlTag.Wbr, TagType.NonClosing);
            RegisterTag( "xml", HtmlTag.Xml, TagType.Other );

            attributeKeyLookupTable = new Hashtable( 69 );
            attributeNameLookupArray = new AttributeInformation[69];
            RegisterAttribute( "abbr", HtmlAttribute.Abbr, true );
            RegisterAttribute( "accesskey", HtmlAttribute.Accesskey, true );
            RegisterAttribute( "align", HtmlAttribute.Align, false );
            RegisterAttribute( "alt", HtmlAttribute.Alt, true );
            RegisterAttribute( "aria-label", HtmlAttribute.AriaLabel, true);
            RegisterAttribute( "autocomplete", HtmlAttribute.AutoComplete, false );
            RegisterAttribute( "axis", HtmlAttribute.Axis, true );
            RegisterAttribute( "background", HtmlAttribute.Background, true, true );
            RegisterAttribute( "bgcolor", HtmlAttribute.Bgcolor, false );
            RegisterAttribute( "border", HtmlAttribute.Border, false );
            RegisterAttribute( "bordercolor", HtmlAttribute.Bordercolor, false );
            RegisterAttribute( "cellpadding", HtmlAttribute.Cellpadding, false );
            RegisterAttribute( "cellspacing", HtmlAttribute.Cellspacing, false );
            RegisterAttribute( "checked", HtmlAttribute.Checked, false );
            RegisterAttribute( "class", HtmlAttribute.Class, true );
            RegisterAttribute( "cols", HtmlAttribute.Cols, false );
            RegisterAttribute( "colspan", HtmlAttribute.Colspan, false );
            RegisterAttribute( "content", HtmlAttribute.Content, true );
            RegisterAttribute( "coords", HtmlAttribute.Coords, false );
            RegisterAttribute( "data-bfield", HtmlAttribute.DataBfield, true);
            RegisterAttribute( "data-bs-dismiss", HtmlAttribute.DataDismiss, true);
            RegisterAttribute("data-empty", HtmlAttribute.DataEmpty, true);
            RegisterAttribute("data-entity", HtmlAttribute.DataEntity, true);
            RegisterAttribute("data-field", HtmlAttribute.DataField, true);
            RegisterAttribute("data-field2", HtmlAttribute.DataField2, true);
            RegisterAttribute("data-id", HtmlAttribute.DataId, true);
            RegisterAttribute("data-key", HtmlAttribute.DataKey, true);
            RegisterAttribute("data-popup", HtmlAttribute.DataPopup, true);
            RegisterAttribute("data-value", HtmlAttribute.DataValue, true);
            RegisterAttribute("data-target-entity", HtmlAttribute.DataTargetEntity, true);
            RegisterAttribute("data-dynamic-editable", HtmlAttribute.DataDynamicEditable, true);
            RegisterAttribute( "dir", HtmlAttribute.Dir, false );
            RegisterAttribute( "disabled", HtmlAttribute.Disabled, false );
            RegisterAttribute( "for", HtmlAttribute.For, false );
            RegisterAttribute( "frameborder", HtmlAttribute.FrameBorder, false);
            RegisterAttribute( "headers", HtmlAttribute.Headers, true );
            RegisterAttribute( "height", HtmlAttribute.Height, false );
            RegisterAttribute( "href", HtmlAttribute.Href, true, true );
            RegisterAttribute( "id", HtmlAttribute.Id, false );
            RegisterAttribute( "longdesc", HtmlAttribute.Longdesc, true, true );
            RegisterAttribute( "maxlength", HtmlAttribute.Maxlength, false );
            RegisterAttribute( "multiple", HtmlAttribute.Multiple, false );
            RegisterAttribute( "name", HtmlAttribute.Name, false );
            RegisterAttribute( "nowrap", HtmlAttribute.Nowrap, false );
            RegisterAttribute( "onclick", HtmlAttribute.Onclick, true );
            RegisterAttribute( "onchange", HtmlAttribute.Onchange, true );
            RegisterAttribute( "readonly", HtmlAttribute.ReadOnly, false );
            RegisterAttribute( "rel", HtmlAttribute.Rel, false );
            RegisterAttribute( "role", HtmlAttribute.Role, false);
            RegisterAttribute( "rows", HtmlAttribute.Rows, false );
            RegisterAttribute( "rowspan", HtmlAttribute.Rowspan, false );
            RegisterAttribute( "rules", HtmlAttribute.Rules, false );
            RegisterAttribute( "scope", HtmlAttribute.Scope, false );
            RegisterAttribute( "selected", HtmlAttribute.Selected, false );
            RegisterAttribute( "shape", HtmlAttribute.Shape, false );
            RegisterAttribute( "size", HtmlAttribute.Size, false );
            RegisterAttribute( "src", HtmlAttribute.Src, true, true );
            RegisterAttribute( "style", HtmlAttribute.Style, false );
            RegisterAttribute( "tabindex", HtmlAttribute.Tabindex, false );
            RegisterAttribute( "target", HtmlAttribute.Target, false );
            RegisterAttribute( "title", HtmlAttribute.Title, true );
            RegisterAttribute( "type", HtmlAttribute.Type, false );
            RegisterAttribute( "usemap", HtmlAttribute.Usemap, false );
            RegisterAttribute( "valign", HtmlAttribute.Valign, false );
            RegisterAttribute( "value", HtmlAttribute.Value, true );
            RegisterAttribute( "vcard_name", HtmlAttribute.VCardName, false );
            RegisterAttribute( "width", HtmlAttribute.Width, false );
            RegisterAttribute( "wrap", HtmlAttribute.Wrap, false );
            RegisterAttribute( "_designerRegion", HtmlAttribute.DesignerRegion, false );

            styleAttributeKeyLookupTable = new Hashtable( 49 );
            styleAttributeNameLookupArray = new StyleAttributeInformation[49];
            RegisterStyleAttribute( "background-color", HtmlStyle.BackgroundColor );
            RegisterStyleAttribute( "background-image", HtmlStyle.BackgroundImage, true, true );
            RegisterStyleAttribute( "border", HtmlStyle.Border);
            RegisterStyleAttribute( "border-collapse", HtmlStyle.BorderCollapse );
            RegisterStyleAttribute( "border-color", HtmlStyle.BorderColor );
            RegisterStyleAttribute( "border-style", HtmlStyle.BorderStyle );
            RegisterStyleAttribute( "border-width", HtmlStyle.BorderWidth );
            RegisterStyleAttribute( "color", HtmlStyle.Color );
            RegisterStyleAttribute( "cursor", HtmlStyle.Cursor );
            RegisterStyleAttribute( "direction", HtmlStyle.Direction );
            RegisterStyleAttribute( "display", HtmlStyle.Display );
            RegisterStyleAttribute( "filter", HtmlStyle.Filter );
            RegisterStyleAttribute( "float", HtmlStyle.Float);
            RegisterStyleAttribute( "font-family", HtmlStyle.FontFamily, true );
            RegisterStyleAttribute( "font-size", HtmlStyle.FontSize );
            RegisterStyleAttribute( "font-style", HtmlStyle.FontStyle );
            RegisterStyleAttribute( "font-variant", HtmlStyle.FontVariant );
            RegisterStyleAttribute( "font-weight", HtmlStyle.FontWeight );
            RegisterStyleAttribute( "height", HtmlStyle.Height );
            RegisterStyleAttribute( "left", HtmlStyle.Left );
            RegisterStyleAttribute( "list-style-image", HtmlStyle.ListStyleImage, true, true );
            RegisterStyleAttribute( "list-style-type", HtmlStyle.ListStyleType );
            RegisterStyleAttribute( "margin", HtmlStyle.Margin );
            RegisterStyleAttribute( "margin-bottom", HtmlStyle.MarginBottom );
            RegisterStyleAttribute( "margin-left", HtmlStyle.MarginLeft );
            RegisterStyleAttribute( "margin-right", HtmlStyle.MarginRight );
            RegisterStyleAttribute( "margin-top", HtmlStyle.MarginTop );
            RegisterStyleAttribute("max-height", HtmlStyle.MaxHeight);
            RegisterStyleAttribute("max-width", HtmlStyle.MaxWidth);
            RegisterStyleAttribute("min-height", HtmlStyle.MinHeight);
            RegisterStyleAttribute("min-width", HtmlStyle.MinWidth);
            RegisterStyleAttribute( "overflow", HtmlStyle.Overflow );
            RegisterStyleAttribute( "overflow-x", HtmlStyle.OverflowX );
            RegisterStyleAttribute( "overflow-y", HtmlStyle.OverflowY );
            RegisterStyleAttribute( "padding", HtmlStyle.Padding );
            RegisterStyleAttribute( "padding-bottom", HtmlStyle.PaddingBottom );
            RegisterStyleAttribute( "padding-left", HtmlStyle.PaddingLeft );
            RegisterStyleAttribute( "padding-right", HtmlStyle.PaddingRight );
            RegisterStyleAttribute( "padding-top", HtmlStyle.PaddingTop );
            RegisterStyleAttribute( "position", HtmlStyle.Position );
            RegisterStyleAttribute( "text-align", HtmlStyle.TextAlign );
            RegisterStyleAttribute( "text-decoration", HtmlStyle.TextDecoration );
            RegisterStyleAttribute( "text-overflow", HtmlStyle.TextOverflow );
            RegisterStyleAttribute( "top", HtmlStyle.Top );
            RegisterStyleAttribute( "vertical-align", HtmlStyle.VerticalAlign );
            RegisterStyleAttribute( "visibility", HtmlStyle.Visibility );
            RegisterStyleAttribute( "white-space", HtmlStyle.WhiteSpace );
            RegisterStyleAttribute( "width", HtmlStyle.Width );
            RegisterStyleAttribute( "z-index", HtmlStyle.ZIndex );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="key"></param>
        /// <param name="tagType"></param>
        private static void RegisterTag( string name, HtmlTag key, TagType tagType )
        {
            string str = name.ToLower( CultureInfo.InvariantCulture );
            tagKeyLookupTable.Add( str, key );
            string closingTag = null;
            if ( key != HtmlTag.Unknown )
            {
                closingTag = "</" + str + '>';
            }
            if ( (int) key < tagNameLookupArray.Length )
            {
                tagNameLookupArray[(int) key] = new TagInformation( name, closingTag, tagType );
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="key"></param>
        /// <param name="encode"></param>
        private static void RegisterAttribute( string name, HtmlAttribute key, bool encode )
        {
            RegisterAttribute( name, key, encode, false );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="key"></param>
        /// <param name="encode"></param>
        /// <param name="isUrl"></param>
        private static void RegisterAttribute( string name, HtmlAttribute key, bool encode, bool isUrl )
        {
            string str = name.ToLower( CultureInfo.InvariantCulture );
            attributeKeyLookupTable.Add( str, key );
            if ( (int) key < attributeNameLookupArray.Length )
            {
                attributeNameLookupArray[(int) key] = new AttributeInformation( name, encode, isUrl );
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attrName"></param>
        /// <returns></returns>
        private static HtmlAttribute GetAttributeKey( string attrName )
        {
            if ( !string.IsNullOrEmpty( attrName ) )
            {
                object attrKey = attributeKeyLookupTable[attrName.ToLower( CultureInfo.InvariantCulture )];
                if ( attrKey != null )
                {
                    return (HtmlAttribute) attrKey;
                }
            }
            return ~HtmlAttribute.Accesskey;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="fEncode"></param>
        /// <returns></returns>
        private static string EncodeAttributeValue( string value, bool fEncode )
        {
            if ( value == null )
            {
                return null;
            }
            if ( !fEncode )
            {
                return value;
            }
            return HttpUtility.HtmlAttributeEncode( value );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attrKey"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private static string EncodeAttributeValue( HtmlAttribute attrKey, string value )
        {
            bool fEncode = true;
            if ( (HtmlAttribute.Accesskey <= attrKey) && ((int) attrKey < attributeNameLookupArray.Length) )
            {
                fEncode = attributeNameLookupArray[(int) attrKey].encode;
            }
            return EncodeAttributeValue( value, fEncode );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagName"></param>
        /// <returns></returns>
        private static HtmlTag GetTagKey( string tagName )
        {
            if ( !string.IsNullOrEmpty( tagName ) )
            {
                object tagKey = tagKeyLookupTable[tagName.ToLower( CultureInfo.InvariantCulture )];
                if ( tagKey != null )
                {
                    return (HtmlTag) tagKey;
                }
            }
            return HtmlTag.Unknown;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagKey"></param>
        /// <returns></returns>
        private static string GetTagName( HtmlTag tagKey )
        {
            int index = (int) tagKey;
            if ( (index >= 0) && (index < tagNameLookupArray.Length) )
            {
                return tagNameLookupArray[index].name;
            }
            return string.Empty;
        }

        private static void RegisterStyleAttribute( string name, HtmlStyle key )
        {
            RegisterStyleAttribute( name, key, false, false );
        }

        private static void RegisterStyleAttribute( string name, HtmlStyle key, bool encode )
        {
            RegisterStyleAttribute( name, key, encode, false );
        }

        private static void RegisterStyleAttribute( string name, HtmlStyle key, bool encode, bool isUrl )
        {
            string str = name.ToLower( CultureInfo.InvariantCulture );
            styleAttributeKeyLookupTable.Add( str, key );
            if ( (int) key < styleAttributeNameLookupArray.Length )
            {
                styleAttributeNameLookupArray[(int) key] = new StyleAttributeInformation( name, encode, isUrl );
            }
        }

        public static HtmlStyle GetStyleKey( string styleName )
        {
            if ( !string.IsNullOrEmpty( styleName ) )
            {
                object obj2 = styleAttributeKeyLookupTable[styleName.ToLower( CultureInfo.InvariantCulture )];
                if ( obj2 != null )
                {
                    return (HtmlStyle) obj2;
                }
            }
            return ~HtmlStyle.BackgroundColor;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="styleKey"></param>
        /// <returns></returns>
        public static string GetStyleName(HtmlStyle styleKey)
        {
            int index = (int) styleKey;
            return index < styleAttributeNameLookupArray.Length 
                ? styleAttributeNameLookupArray[index].name 
                : styleKey.ToString();
        }

        #endregion

        private readonly TextWriter writer;
        private RenderAttribute[] _attrList;
        private int _attrCount;
        private int _styleCount;
        private RenderStyle[] _styleList;
        private int _endTagCount;
        private TagStackEntry[] _endTags;
        private HtmlTag _tagKey;
        private string _tagName;
        private int _tagIndex;

        private int focusIndex;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public HtmlWriter(TextWriter writer)
        {
            this.writer = writer;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="targetClientId"></param>
        /// <param name="nonce"></param>
        public HtmlWriter(TextWriter writer, string targetClientId, Comb nonce)
        {
            this.writer = writer;
            TargetClientId = targetClientId;
            Nonce = nonce;
        }

        /// <summary>
        /// 
        /// </summary>
        public override Encoding Encoding
        {
            get { return writer.Encoding; }
        }

        /// <summary>
        /// 需要呈现的目标控件的ClientId，默认为null，即不限制
        /// </summary>
        public string TargetClientId
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Nonce
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int PeepFocusIndex()
        {
            return focusIndex;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int TakeFocusIndex()
        {
            return ++focusIndex;
        }

        #region 标签

        /// <summary>
        /// 
        /// </summary>
        private HtmlTag TagKey
        {
            get { return _tagKey; }
            set
            {
                _tagIndex = (int) value;
                if ( (_tagIndex < 0) || (_tagIndex >= tagNameLookupArray.Length) )
                {
                    throw new ArgumentOutOfRangeException( "value", string.Format("Tag {0} is not supported!", value) );
                }
                _tagKey = value;
                if ( value != HtmlTag.Unknown )
                {
                    _tagName = tagNameLookupArray[_tagIndex].name;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private string TagName
        {
            get { return _tagName; }
            set
            {
                _tagName = value;
                _tagKey = GetTagKey( _tagName );
                _tagIndex = (int) _tagKey;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagName"></param>
        public void RenderBeginTag( string tagName )
        {
            TagName = tagName;
            RenderBeginTag( _tagKey );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagKey"></param>
        public void RenderBeginTag( HtmlTag tagKey )
        {
            TagKey = tagKey;

            writer.Write( '<' );
            writer.Write( TagName );

            TagInformation information = tagNameLookupArray[_tagIndex];
            TagType tagType = information.tagType;
            string endTag = information.tagType == TagType.NonClosing ? null : information.closingTag ?? (tagKey == HtmlTag.Unknown ? "</" + TagName + ">" : null);

            // 属性
            string directStyleValue = null;
            for ( int i = 0; i < _attrCount; i++ )
            {
                RenderAttribute attribute = _attrList[i];
                if ( attribute.key == HtmlAttribute.Style )
                {
                    directStyleValue = attribute.value;
                }
                else
                {
                    writer.Write( ' ' );
                    writer.Write( attribute.name );
                    if ( attribute.value != null )
                    {
                        writer.Write( "=\"" );
                        string url = attribute.value;
                        if ( attribute.isUrl && ((attribute.key != HtmlAttribute.Href) || !url.StartsWith( "javascript:", StringComparison.Ordinal )) )
                        {
                            url = HttpUtility.UrlPathEncode( url );
                        }
                        if ( attribute.encode )
                        {
                            HttpUtility.HtmlAttributeEncode( url, writer );
                        }
                        else
                        {
                            writer.Write( url );
                        }
                        writer.Write( '"' );
                    }
                }
            }

            // 内嵌样式
            if ( (_styleCount > 0) || (directStyleValue != null) )
            {
                writer.Write( ' ' );
                writer.Write( "style" );
                writer.Write( "=\"" );
                WriteStyleAttributes( writer, _styleList, _styleCount );
                if ( directStyleValue != null )
                {
                    writer.Write( directStyleValue );
                }
                writer.Write( '"' );
            }

            if ( tagType == TagType.NonClosing )
            {
                writer.Write( " />" );
            }
            else
            {
                writer.Write( '>' );
            }

            PushEndTag( endTag );
            _attrCount = 0;
            _styleCount = 0;
        }

        /// <summary>
        /// 
        /// </summary>
        public void RenderEndTag()
        {
            string str = PopEndTag();
            if ( str != null )
            {
                if ( tagNameLookupArray[_tagIndex].tagType == TagType.Inline )
                {
                    //this._inlineCount--;
                    Write( str );
                }
                else
                {
                    //this.WriteLine();
                    Write( str );
                }
            }
        }

        private void PushEndTag( string endTag )
        {
            if ( _endTags == null )
            {
                _endTags = new TagStackEntry[0x10];
            }
            else if ( _endTagCount >= _endTags.Length )
            {
                TagStackEntry[] destinationArray = new TagStackEntry[_endTags.Length * 2];
                Array.Copy( _endTags, destinationArray, _endTags.Length );
                _endTags = destinationArray;
            }
            _endTags[_endTagCount].tagKey = _tagKey;
            _endTags[_endTagCount].endTagText = endTag;
            _endTagCount++;
        }

        private string PopEndTag()
        {
            if ( _endTagCount <= 0 )
            {
                // 不配对
                throw new InvalidOperationException( "HTMLTextWriterUnbalancedPop" );
            }
            _endTagCount--;
            TagStackEntry tse = _endTags[_endTagCount];
            TagKey = tse.tagKey;
            return tse.endTagText;
        }

        /// <summary>
        /// 未结束的标签数量
        /// </summary>
        public int UnclosedTagCount
        {
            get { return _endTagCount; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="count"></param>
        public void RenderEndTag(int count)
        {
            for (int i = 0; i < count; i++)
            {
                RenderEndTag();
            }
        }

        #endregion

        #region 属性

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public void AddAttribute( string name, string value )
        {
            HtmlAttribute attributeKey = GetAttributeKey( name );
            value = EncodeAttributeValue( attributeKey, value );
            AddAttribute( name, value, attributeKey, false, false );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void AddAttribute( HtmlAttribute key, string value )
        {
            int index = (int) key;
            if ( (index >= 0) && (index < attributeNameLookupArray.Length) )
            {
                AttributeInformation information = attributeNameLookupArray[index];
                AddAttribute( information.name, value, key, information.encode, information.isUrl );
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="fEndode"></param>
        public void AddAttribute( string name, string value, bool fEndode )
        {
            value = EncodeAttributeValue( value, fEndode );
            AddAttribute( name, value, GetAttributeKey( name ), false, false );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="fEncode"></param>
        public void AddAttribute( HtmlAttribute key, string value, bool fEncode )
        {
            int index = (int) key;
            if ( (index >= 0) && (index < attributeNameLookupArray.Length) )
            {
                AttributeInformation information = attributeNameLookupArray[index];
                AddAttribute( information.name, value, key, fEncode, information.isUrl );
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="key"></param>
        /// <param name="encode"></param>
        /// <param name="isUrl"></param>
        private void AddAttribute( string name, string value, HtmlAttribute key, bool encode, bool isUrl )
        {
            RenderAttribute attribute;
            if ( _attrList == null )
            {
                _attrList = new RenderAttribute[20];
            }
            else if ( _attrCount >= _attrList.Length )
            {
                RenderAttribute[] destinationArray = new RenderAttribute[_attrList.Length * 2];
                Array.Copy( _attrList, destinationArray, _attrList.Length );
                _attrList = destinationArray;
            }
            attribute.name = name;
            attribute.value = value;
            attribute.key = key;
            attribute.encode = encode;
            attribute.isUrl = isUrl;
            _attrList[_attrCount] = attribute;
            _attrCount++;
        }

        #endregion

        #region 写入内嵌样式

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public void AddStyleAttribute( string name, string value )
        {
            AddStyleAttribute( name, value, GetStyleKey( name ) );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void AddStyleAttribute(HtmlStyle key, string value)
        {
            AddStyleAttribute(GetStyleName(key), value, key);
        }

        private void AddStyleAttribute( string name, string value, HtmlStyle key )
        {
            RenderStyle style;
            if ( _styleList == null )
            {
                _styleList = new RenderStyle[20];
            }
            else if ( _styleCount > _styleList.Length )
            {
                RenderStyle[] destinationArray = new RenderStyle[_styleList.Length * 2];
                Array.Copy( _styleList, destinationArray, _styleList.Length );
                _styleList = destinationArray;
            }
            style.name = name;
            style.key = key;
            string str = value;
            if ( IsStyleEncoded( key ) )
            {
                str = HttpUtility.HtmlAttributeEncode( value );
            }
            style.value = str;
            _styleList[_styleCount] = style;
            _styleCount++;
        }

        private static bool IsStyleEncoded( HtmlStyle styleKey )
        {
            if ( (styleKey >= 0) && ((int) styleKey < styleAttributeNameLookupArray.Length) )
            {
                return styleAttributeNameLookupArray[(int) styleKey].encode;
            }
            return true;
        }

        private static void WriteStyleAttributes( TextWriter writer, RenderStyle[] styles, int count )
        {
            for ( int i = 0; i < count; i++ )
            {
                RenderStyle style = styles[i];
                WriteStyleAttribute( writer, style.key, style.name, style.value );
            }
        }

        private static void WriteStyleAttribute( TextWriter writer, HtmlStyle key, string name, string value )
        {
            writer.Write( name );
            writer.Write( ':' );
            bool isUrl = false;
            if ( key != ~HtmlStyle.BackgroundColor )
            {
                isUrl = attributeNameLookupArray[(int) key].isUrl;
            }
            if ( !isUrl )
            {
                writer.Write( value );
            }
            else
            {
                WriteUrlAttribute( writer, value );
            }
            writer.Write( ';' );
        }

        private static void WriteUrlAttribute( TextWriter writer, string url )
        {
            string str = url;
            if ( StringStartsWith( url, "url(" ) )
            {
                int startIndex = 4;
                int length = url.Length - 4;
                if ( StringEndsWith( url, ')' ) )
                {
                    length--;
                }
                str = url.Substring( startIndex, length ).Trim();
            }
            writer.Write( "url(" );
            writer.Write( HttpUtility.UrlPathEncode( str ) );
            writer.Write( ")" );
        }

        internal static unsafe bool StringStartsWith( string s1, string s2 )
        {
            if ( s2.Length > s1.Length )
            {
                return false;
            }
            fixed ( char* str = s1 )
            {
                char* chPtr = str;
                fixed ( char* str2 = s2 )
                {
                    char* chPtr2 = str2;
                    char* chPtr3 = chPtr;
                    char* chPtr4 = chPtr2;
                    int length = s2.Length;
                    while ( length-- > 0 )
                    {
                        chPtr3++;
                        chPtr4++;
                        if ( chPtr3[0] != chPtr4[0] )
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        internal static bool StringEndsWith( string s, char c )
        {
            int length = s.Length;
            return ((length != 0) && (s[length - 1] == c));
        }

        internal static unsafe bool StringEndsWith( string s1, string s2 )
        {
            int num = s1.Length - s2.Length;
            if ( num < 0 )
            {
                return false;
            }
            fixed ( char* str = s1 )
            {
                char* chPtr = str;
                fixed ( char* str2 = s2 )
                {
                    char* chPtr2 = str2;
                    char* chPtr3 = chPtr + num;
                    char* chPtr4 = chPtr2;
                    int length = s2.Length;
                    while ( length-- > 0 )
                    {
                        chPtr3++;
                        chPtr4++;
                        if ( chPtr3[0] != chPtr4[0] )
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        #endregion

        #region 重载基本方法

        public override void Write( bool value )
        {
            writer.Write( value );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public override void Write( char value )
        {
            writer.Write( value );
        }

        public override void Write( char[] buffer )
        {
            writer.Write( buffer );
        }

        public override void Write( char[] buffer, int index, int count )
        {
            writer.Write( buffer, index, count );
        }

        public override void Write( decimal value )
        {
            writer.Write( value );
        }

        public override void Write( double value )
        {
            writer.Write( value );
        }

        public override void Write( float value )
        {
            writer.Write( value );
        }

        public override void Write( int value )
        {
            writer.Write( value );
        }

        public override void Write( long value )
        {
            writer.Write( value );
        }

        public override void Write( object value )
        {
            writer.Write( value );
        }

        public override void Write( string format, object arg0 )
        {
            writer.Write( format, arg0 );
        }

        public override void Write( string format, object arg0, object arg1 )
        {
            writer.Write( format, arg0, arg1 );
        }

        public override void Write( string format, object arg0, object arg1, object arg2 )
        {
            writer.Write( format, arg0, arg1, arg2 );
        }

        public override void Write( string format, params object[] arg )
        {
            writer.Write( format, arg );
        }

        public override void Write( string value )
        {
            writer.Write( value );
        }

        public override void Write( uint value )
        {
            writer.Write( value );
        }

        public override void Write( ulong value )
        {
            writer.Write( value );
        }

        public override void WriteLine()
        {
            writer.WriteLine();
        }

        public override void WriteLine( bool value )
        {
            writer.WriteLine( value );
        }

        public override void WriteLine( char value )
        {
            writer.WriteLine( value );
        }

        public override void WriteLine( char[] buffer )
        {
            writer.WriteLine( buffer );
        }

        public override void WriteLine( char[] buffer, int index, int count )
        {
            writer.WriteLine( buffer, index, count );
        }

        public override void WriteLine( decimal value )
        {
            writer.WriteLine( value );
        }

        public override void WriteLine( double value )
        {
            writer.WriteLine( value );
        }

        public override void WriteLine( float value )
        {
            writer.WriteLine( value );
        }

        public override void WriteLine( int value )
        {
            writer.WriteLine( value );
        }

        public override void WriteLine( long value )
        {
            writer.WriteLine( value );
        }

        public override void WriteLine( object value )
        {
            writer.WriteLine( value );
        }

        public override void WriteLine( string format, object arg0 )
        {
            writer.WriteLine( format, arg0 );
        }

        public override void WriteLine( string format, object arg0, object arg1 )
        {
            writer.WriteLine( format, arg0, arg1 );
        }

        public override void WriteLine( string format, object arg0, object arg1, object arg2 )
        {
            writer.WriteLine( format, arg0, arg1, arg2 );
        }

        public override void WriteLine( string format, params object[] arg )
        {
            writer.WriteLine( format, arg );
        }

        public override void WriteLine( string value )
        {
            writer.WriteLine( value );
        }

        public override void WriteLine( uint value )
        {
            writer.WriteLine( value );
        }

        public override void WriteLine( ulong value )
        {
            writer.WriteLine( value );
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        public void WriteInlineComment(string comment)
        {
            writer.Write("<!--");
            HttpUtil.HtmlEncode(comment, writer);
            writer.Write("-->");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        public void WriteComment(string comment)
        {
            writer.WriteLine("<!--");
            HttpUtil.HtmlEncode(comment, writer);
            writer.WriteLine();
            writer.Write("-->");
        }

        /// <summary>
        /// 呈现隐藏值控件
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public void RenderInputHidden(string name, string value)
        {
            RenderInputHidden(null, name, value);
        }

        /// <summary>
        /// 呈现隐藏值控件
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public void RenderInputHidden(string id, string name, string value)
        {
            ArgumentValidation.CheckNull(nameof(name), name);

            AddAttribute(HtmlAttribute.Type, HtmlAttributeValue.HIDDEN);
            AddAttribute(HtmlAttribute.Name, name);
            if (!String.IsNullOrEmpty(id))
            {
                AddAttribute(HtmlAttribute.Id, id);
            }
            if (value != null)
            {
                AddAttribute(HtmlAttribute.Value, value);
            }
            RenderBeginTag(HtmlTag.Input);
            RenderEndTag();
        }

        /// <summary>
        /// 尝试加入Nonce属性，需要则加，不需要则不加
        /// </summary>
        public void TryAddNonce()
        {
            if (!Nonce.IsEmpty)
            {
                AddAttribute("nonce", Nonce.ToString());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="namedImports"></param>
        /// <param name="src"></param>
        public void WriteScriptImport(string namedImports, string src)
        {
            writer.Write("import ");

            if (string.IsNullOrEmpty(namedImports))
            {
                writer.Write("{}");
            }
            else
            {
                writer.Write(namedImports);
            }

            writer.Write(" from \"");
            writer.Write(HttpUtility.JavaScriptStringEncode(src));
            writer.WriteLine("\";");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="src"></param>
        /// <param name="defer"></param>
        public void RenderScript(string src, bool defer = true)
        {
            AddAttribute(HtmlAttribute.Src, src);
            // 仅整页呈现时启用defer
            defer = defer && string.IsNullOrEmpty(TargetClientId);
            if (defer)
            {
                AddAttribute("defer", null);
            }
            RenderBeginTag(HtmlTag.Script);
            RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="statement"></param>
        /// <param name="isModule"></param>
        /// <param name="defer"></param>
        /// <param name="useCurrentScript"></param>
        public void RenderInbuiltScript(string statement, bool isModule = false, bool defer = true, bool useCurrentScript = false)
        {
            // 仅整页呈现时启用defer
            defer = defer && string.IsNullOrEmpty(TargetClientId);

            if (isModule)
            {
                AddAttribute(HtmlAttribute.Type, "module");
                defer = false;
            }
            else if (defer)
            {
                AddAttribute("defer", null);
            }
            TryAddNonce();
            RenderBeginTag(HtmlTag.Script);

            if (useCurrentScript)
            {
                writer.WriteLine("{const currentScript = document.currentScript;");
            }
            if (defer)
            {
                writer.WriteLine("document.addEventListener('DOMContentLoaded',function(){");
            }

            Write(statement);

            writer.WriteLine();
            if (defer)
            {
                writer.WriteLine("});");
            }
            if (useCurrentScript)
            {
                writer.WriteLine("}");
            }

            RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="href"></param>
        public void RenderLinkStyleSheet(string href)
        {
            AddAttribute(HtmlAttribute.Rel, "stylesheet");
            AddAttribute(HtmlAttribute.Href, href);
            AddAttribute(HtmlAttribute.Type, "text/css");
            RenderBeginTag(HtmlTag.Link);
            RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="statement"></param>
        /// <param name="isModule"></param>
        public void RenderInbuiltStyle(string statement)
        {
            TryAddNonce();
            RenderBeginTag(HtmlTag.Style);
            Write(statement);
            RenderEndTag();
        }

        #region 内嵌类 - 标签信息

        /// <summary>
        /// 标签信息
        /// </summary>
        private sealed class TagInformation
        {
            public readonly string name;
            public readonly string closingTag;
            public readonly TagType tagType;

            public TagInformation( string name, string closingTag, TagType tagType )
            {
                this.name = name;
                this.closingTag = closingTag;
                this.tagType = tagType;
            }
        }

        #endregion

        #region 内嵌类 - 属性信息

        /// <summary>
        /// 属性信息
        /// </summary>
        private sealed class AttributeInformation
        {
            public readonly string name;
            public readonly bool encode;
            public readonly bool isUrl;

            public AttributeInformation( string name, bool encode, bool isUrl )
            {
                this.name = name;
                this.isUrl = isUrl;
                this.encode = encode;
            }
        }

        #endregion

        #region 内嵌枚举 - 标签类型

        /// <summary>
        /// 
        /// </summary>
        private enum TagType
        {
            Inline,
            NonClosing,
            Other
        }

        #endregion

        #region 内嵌结构

        [StructLayout( LayoutKind.Sequential )]
        private struct RenderAttribute
        {
            public string name;
            public string value;
            public HtmlAttribute key;
            public bool encode;
            public bool isUrl;
        }

        [StructLayout( LayoutKind.Sequential )]
        internal struct RenderStyle
        {
            public string name;
            public string value;
            public HtmlStyle key;
        }

        [StructLayout( LayoutKind.Sequential )]
        private struct TagStackEntry
        {
            public HtmlTag tagKey;
            public string endTagText;
        }

        [StructLayout( LayoutKind.Sequential )]
        private struct StyleAttributeInformation
        {
            public string name;
            public bool isUrl;
            public bool encode;

            public StyleAttributeInformation( string name, bool encode, bool isUrl )
            {
                this.name = name;
                this.encode = encode;
                this.isUrl = isUrl;
            }
        }

        #endregion
    }
}