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
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Globalization;
using Ea.Net;
using Ea.Text;
using Ea.Xml;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Ea.Web.UI
{
    /// <summary>
    /// Html文本控件，内容会进行编码后呈现
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Text))]
    [GuidAttribute("b3d77403-2f77-4a9f-803b-7cd99691b42b")] //0374d7b3772f9f4a803b7cd99691b42b
    public class HtmlText : Control
    {
        /// <summary>
        /// Html文本控件，内容会进行编码后呈现
        /// </summary>
        public HtmlText()
        {
        }

        /// <summary>
        /// Html文本控件，内容会进行编码后呈现
        /// </summary>
        /// <param name="value"></param>
        public HtmlText(string value)
        {
            Value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public HtmlText(object value)
        {
            if (value is AbstractText text)
            {
                Value = text;
            }
            else if (value is Enum)
            {
                Value = new EnumText(value);
            }
            else
            {
                Value = value.ToString();
            }
        }

        /// <summary>
        /// 文本
        /// </summary>
        [XmlElement(false)]
        public AbstractText Value
        {
            get;
            set;
        }

        /// <summary>
        /// 文本动态计算
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool Evaluable
        {
            get;
            set;
        }

        /// <summary>
        /// 设计时文本（设计时友好显示）
        /// </summary>
        [XmlIgnoreValue("")]
        public string DesigningValue
        {
            get;
            set;
        }

        /// <summary>
        /// 是否允许回车，暂不对外开放
        /// </summary>
        [XmlIgnore]
        public bool EnableCrLf
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public HtmlText SetEnableCrLf(bool value)
        {
            EnableCrLf = value;
            return this;
        }

        /// <summary>
        /// 添加数据上下文绑定事件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="action"></param>
        /// <returns></returns>
        public HtmlText AddDataBinding<T>(Action<HtmlText, T> action)
        {
            ArgumentValidation.CheckNull(nameof(action), action);
            AddDataBinding(delegate (DataContext dc, Control control)
            {
                IDataControl dataControl = control as IDataControl;
                T data = dc.Get<T>(dataControl != null ? dataControl.DataName : String.Empty);
                action((HtmlText)control, data);
            });
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            string actualContent = Value?.Get(RunningContext);

            if (IsDesignable)
            {
                // 这里采用了生僻的bdo标签，是为了避免对已有样式造成破坏
                writer.AddAttribute(HtmlAttribute.Id, ClientId);
                writer.RenderBeginTag(HtmlTag.Bdo);
                if (!string.IsNullOrEmpty(DesigningValue))
                {
                    WriteText(writer, DesigningValue);
                }
                else
                {
                    WriteText(writer, actualContent ?? Formatter.SPACE);
                }
                writer.RenderEndTag();
                return;
            }

            if (Evaluable && !string.IsNullOrEmpty(actualContent))
            {
                actualContent = new DynamicText(actualContent).Evaluate(RunningContext, CreateExpressionContext());
            }
            if (!String.IsNullOrEmpty(actualContent))
            {
                WriteText(writer, actualContent);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="text"></param>
        private void WriteText(HtmlWriter writer, string text)
        {
            if (EnableCrLf)
            {
                writer.Write(WebUtil.ToHtml(text));
            }
            else
            {
                HttpUtil.HtmlEncode(text, writer);
            }
        }

        /// <summary>
        /// 直接估值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static HtmlText Eval<T>(string evalStatement)
        {
            HtmlText text = new HtmlText();

            text.AddDataBinding(delegate(DataContext dataContext, Control control)
                                          {
                                              Kernel kernel = control.Kernel;
                                              T value = dataContext.Get<T>();
                                              object result = string.IsNullOrEmpty(evalStatement) ? value : Ea.Eval.Do(kernel, value, evalStatement);
                                              if (result == null)
                                              {
                                                  return;
                                              }

                                              if (kernel.Plain.IsSerializable(result.GetType()))
                                              {
                                                  control.As<HtmlText>().Value = kernel.Plain.Serialize(result);
                                              }
                                              else
                                              {
                                                  control.As<HtmlText>().Value = result.ToString();
                                              }
                                          });

            return text;
        }

        /// <summary>
        /// 直接估值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static HtmlText EvalModelComment<T>(string evalStatement)
        {
            return Eval<T>(String.IsNullOrEmpty(evalStatement) ? UsualProperty.MODEL_COMMENT : String.Format("{0}.{1}", evalStatement, UsualProperty.MODEL_COMMENT));
        }

        /// <summary>
        /// 函数返回值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="func"></param>
        /// <returns></returns>
        public static HtmlText Func<T>(Func<T, string> func)
        {
            HtmlText text = new HtmlText();

            text.AddDataBinding(delegate (DataContext dataContext, Control control)
            {
                Kernel kernel = control.Kernel;
                T value = dataContext.Get<T>();
                control.As<HtmlText>().Value = func(value);
            });

            return text;
        }

        /// <summary>
        /// 估值结果为多语言文本或具有名为DisplayName的多语言文本属性的对象，显示该多语言文本当前文字
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static HtmlText DisplayName<T>(string evalStatement)
        {
            HtmlText text = new HtmlText();

            text.AddDataBinding(delegate(DataContext dataContext, Control control)
                                          {
                                              T value = dataContext.Get<T>();
                                              object result = string.IsNullOrEmpty(evalStatement) ? value : Ea.Eval.Do(control.Kernel, value, evalStatement);
                                              if (result == null)
                                              {
                                                  return;
                                              }

                                              if (!(result is MultilingualText))
                                              {
                                                  result = Ea.Eval.Do(control.Kernel, result, UsualProperty.DISPLAY_NAME);
                                              }
                                              control.As<HtmlText>().Value = ((MultilingualText) result).Get(control.RunningContext);
                                          });

            return text;
        }

        /// <summary>
        /// 设计时显示名
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static HtmlText DesigningDisplayName<T>(string evalStatement)
        {
            HtmlText text = new HtmlText();

            text.AddDataBinding(delegate (DataContext dataContext, Control control)
            {
                T value = dataContext.Get<T>();
                IMetaModel result = (string.IsNullOrEmpty(evalStatement) ? value : Ea.Eval.Do(control.Kernel, value, evalStatement)) as IMetaModel;
                if (result == null)
                {
                    return;
                }
                control.As<HtmlText>().Value = result.GetDesigningDisplayName(control.RunningContext);
            });

            return text;
        }

        /// <summary>
        /// 估值目标结果，使用枚举值及类型的友好名称
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static HtmlText EvalResource<T>(string evalStatement)
        {
            HtmlText text = new HtmlText();

            text.AddDataBinding(delegate(DataContext dataContext, Control control)
                                          {
                                              T value = dataContext.Get<T>();
                                              object result = string.IsNullOrEmpty(evalStatement) ? value : Ea.Eval.Do(control.Kernel, value, evalStatement);
                                              if (result == null)
                                              {
                                                  return;
                                              }

                                              Type resultType = result.GetType();
                                              HtmlText t = control.As<HtmlText>();
                                              if (resultType.IsEnum)
                                              {
                                                  t.Value = t.GetString(result);
                                              }
                                              else
                                              {
                                                  t.Value = result is Type ? t.Resource.GetString((Type) result) : t.Resource.GetString(resultType);
                                              }
                                          });

            return text;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static HtmlText EvalDesigningDisplayName<T>(string evalStatement)
        {
            HtmlText text = new HtmlText();

            text.AddDataBinding(delegate(DataContext dataContext, Control control)
                                          {
                                              T value = dataContext.Get<T>();
                                              object result = string.IsNullOrEmpty(evalStatement) ? value : Ea.Eval.Do(control.Kernel, value, evalStatement);
                                              if (result != null)
                                              {
                                                  control.As<HtmlText>().Value = ((IDesigningDisplayName) result).GetDesigningDisplayName(control.RunningContext);
                                              }
                                          });

            return text;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static HtmlText EvalDesigningPrompt<T>(string evalStatement)
        {
            HtmlText text = new HtmlText();
            text.AddDataBinding( (dataContext, control) =>
                {
                    T value = dataContext.Get<T>();
                    object result = string.IsNullOrEmpty(evalStatement) ? value : Ea.Eval.Do(control.Kernel, value, evalStatement);
                    if (result != null)
                    {
                        control.As<HtmlText>().Value = ((IDesigningPrompt) result).GetDesigningPrompt(control.RunningContext);
                    }
                });
            return text;
        }

        #region 绑定布尔值

        /// <summary>
        /// 绑定布尔值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static HtmlText Boolean<T>(string evalStatement)
        {
            HtmlText text = new HtmlText();

            text.AddDataBinding((dataContext, control) =>
                {
                    T value = dataContext.Get<T>();
                    bool result = Ea.Eval.Do<bool>(control.Kernel, value, evalStatement);
                    string text = control.GetString(result ? UsualText.PropertyTrue : UsualText.PropertyFalse);
                    if (string.IsNullOrEmpty(text))
                    {
                        text = result.ToString();
                    }
                    control.As<HtmlText>().Value = text;
                });

            return text;
        }

        /// <summary>
        /// 绑定布尔值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <param name="meaning"></param>
        /// <returns></returns>
        public static HtmlText Boolean<T>(string evalStatement, BooleanMeaning meaning)
        {
            HtmlText text = new HtmlText();

            text.AddDataBinding((dataContext, control) =>
            {
                T value = dataContext.Get<T>();
                bool result = Ea.Eval.Do<bool>(control.Kernel, value, evalStatement);
                string text = BooleanUtil.GetDisplayName(control.Kernel, meaning, result);
                if (string.IsNullOrEmpty(text))
                {
                    text = control.GetString(result ? UsualText.PropertyTrue : UsualText.PropertyFalse);
                    if (string.IsNullOrEmpty(text))
                    {
                        text = result.ToString();
                    }
                }
                control.As<HtmlText>().Value = text;
            });

            return text;
        }

        /// <summary>
        /// 绑定布尔值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public static HtmlText BooleanProperty<T>(string propertyName)
        {
            HtmlText text = new HtmlText();

            text.AddDataBinding((dataContext, control) =>
            {
                T value = dataContext.Get<T>();
                bool result = Ea.Eval.Do<bool>(control.Kernel, value, propertyName);
                string text = BooleanUtil.GetDisplayName<T>(control.Kernel, propertyName, result);
                if (string.IsNullOrEmpty(text))
                {
                    text = control.GetString(result ? UsualText.PropertyTrue : UsualText.PropertyFalse);
                    if (string.IsNullOrEmpty(text))
                    {
                        text = result.ToString();
                    }
                }
                control.As<HtmlText>().Value = text;
            });

            return text;
        }

        #endregion

        #region 绑定文件大小（内存容量等）

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static HtmlText MemorySize<T>(string evalStatement)
        {
            HtmlText text = new HtmlText();

            text.AddDataBinding(delegate(DataContext dataContext, Control control)
                                          {
                                              T value = dataContext.Get<T>();
                                              object result = string.IsNullOrEmpty(evalStatement) ? value : Ea.Eval.Do(control.Kernel, value, evalStatement);
                                              if (result != null)
                                              {
                                                  control.As<HtmlText>().Value = Formatter.MemorySize(Convert.ToInt64(result));
                                              }
                                          });

            return text;
        }

        #endregion

        #region 绑定实体表

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static HtmlText Entity<T>(string evalStatement)
        {
            return new HtmlText().BindEntity<T>(evalStatement);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public HtmlText BindEntity<T>(string evalStatement)
        {
            AddDataBinding(delegate(DataContext dataContext, Control control)
                                    {
                                        T data = dataContext.Get<T>();
                                        object entity = string.IsNullOrEmpty(evalStatement) ? data : Ea.Eval.Do(control.Kernel, data, evalStatement);
                                        if (entity == null)
                                        {
                                            return;
                                        }

                                        string entityName;
                                        if (entity is Entity)
                                        {
                                            entityName = ((Entity)entity).Name;
                                        }
                                        else
                                        {
                                            entityName = (string)entity;
                                            if (string.IsNullOrEmpty(entityName))
                                            {
                                                return;
                                            }
                                        }
                                        Bentity bentity = control.Service<IBentityService>().Get(entityName);
                                        control.As<HtmlText>().Value = bentity.GetDesigningDisplayName(control.RunningContext);
                                    });
            return this;
        }

        #endregion

        #region 绑定实体表项

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public static HtmlText EntityItem<T>(string evalStatement)
        {
            return new HtmlText().BindEntityItem<T>(evalStatement);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <returns></returns>
        public HtmlText BindEntityItem<T>(string evalStatement)
        {
            AddDataBinding(delegate(DataContext dataContext, Control control)
                                    {
                                        T data = dataContext.Get<T>();
                                        EntityItem entityItem = (EntityItem) (string.IsNullOrEmpty(evalStatement) ? data : Ea.Eval.Do(control.Kernel, data, evalStatement));
                                        if (entityItem == null)
                                        {
                                            return;
                                        }
                                        Bentity bentity = control.Service<IBentityService>().Get(entityItem.Parent.Name);
                                        Bfield bfield;
                                        if (bentity.Fields.TryGetByEntityItem(entityItem.Name, out bfield))
                                        {
                                            control.As<HtmlText>().Value = bfield.GetDesigningDisplayName(control.RunningContext);
                                        }
                                        else
                                        {
                                            control.As<HtmlText>().Value = entityItem.GetFullName();
                                        }
                                    });
            return this;
        }

        #endregion
    }
}