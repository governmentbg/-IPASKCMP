using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Html;

    public static class HtmlExtensions
    {
        public static MvcHtmlString LocalizedText(this HtmlHelper html, string Code)
        {
            using (var context = new Kontrax.InfoCenter.DAL.InfoCenterEntities()){
                var text = context.Texts.Where(i => i.CODE == Code && i.LOCALE == System.Threading.Thread.CurrentThread.CurrentCulture.Name.Substring(0,2)).FirstOrDefault();
                if (text == null){
                    text = context.Texts.Where(i => i.CODE == Code && i.LOCALE == "bg").FirstOrDefault();
                }

                string value = text != null? text.VALUE: String.Empty;
                return MvcHtmlString.Create(value);
            }
        }

        public static MvcHtmlString LocalizedDescription(this HtmlHelper html, string Code)
        {
            using (var context = new Kontrax.InfoCenter.DAL.InfoCenterEntities())
            {
                var text = context.Texts.Where(i => i.CODE == Code && i.LOCALE == System.Threading.Thread.CurrentThread.CurrentCulture.Name.Substring(0, 2)).FirstOrDefault();
                if (text == null)
                {
                    text = context.Texts.Where(i => i.CODE == Code && i.LOCALE == "bg").FirstOrDefault();
                }

                string value = text != null ? text.DESCRIPTION : String.Empty;
                return MvcHtmlString.Create(value);
            }
        }

        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "This is an appropriate nesting of generic types")]
        public static MvcHtmlString LabelForRequired<TModel, TValue>(this HtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, string labelText = "")
        {
            return LabelHelper(html,
                ModelMetadata.FromLambdaExpression(expression, html.ViewData),
                ExpressionHelper.GetExpressionText(expression), labelText);
        }

        private static MvcHtmlString LabelHelper(HtmlHelper html,
           ModelMetadata metadata, string htmlFieldName, string labelText)
        {
            if (string.IsNullOrEmpty(labelText))
            {
                labelText = metadata.DisplayName ?? metadata.PropertyName ?? htmlFieldName.Split('.').Last();
            }

            if (string.IsNullOrEmpty(labelText))
            {
                return MvcHtmlString.Empty;
            }

            bool isRequired = metadata.IsRequired;

            //if (metadata.ContainerType != null)
            //{
            //    isRequired = metadata.ContainerType.GetProperty(metadata.PropertyName)
            //                    .GetCustomAttributes(typeof(RequiredAttribute), false)
            //                    .Length == 1;
            //}

            TagBuilder tag = new TagBuilder("label");
            tag.Attributes.Add(
                "for",
                TagBuilder.CreateSanitizedId(
                    html.ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldName(htmlFieldName)
                )
            );

            if (isRequired)
                tag.Attributes.Add("class", "label-required");

            tag.SetInnerText(labelText);

            var output = tag.ToString(TagRenderMode.Normal);


            if (isRequired)
            {
                var asteriskTag = new TagBuilder("span");
                asteriskTag.Attributes.Add("class", "required");
                asteriskTag.SetInnerText("*");
                output += asteriskTag.ToString(TagRenderMode.Normal);
            }
            return MvcHtmlString.Create(output);
        }

        public static MvcForm BeginFileForm(this HtmlHelper html)
        {
            return html.BeginForm(null, null, FormMethod.Post, new { enctype = "multipart/form-data" });
        }

        public static MvcHtmlString File(this HtmlHelper html, string name, bool multiple)
        {
            var tb = new TagBuilder("input");
            tb.Attributes.Add("type", "file");
            tb.Attributes.Add("name", name);
            tb.GenerateId(name);

            if (multiple)
                tb.Attributes.Add("multiple", "multiple");

            return MvcHtmlString.Create(tb.ToString(TagRenderMode.SelfClosing));
        }

        public static MvcHtmlString File(this HtmlHelper html, string name)
        {
            return html.File(name, false);
        }

        public static MvcHtmlString MultipleFileFor<TModel, TProperty>(this HtmlHelper<TModel> html,
               Expression<Func<TModel, TProperty>> expression)
        {
            string name = GetFullPropertyName(expression);
            return html.File(name, true);
        }

        public static MvcHtmlString FileFor<TModel, TProperty>(this HtmlHelper<TModel> html,
                      Expression<Func<TModel, TProperty>> expression)
        {
            string name = GetFullPropertyName(expression);
            return html.File(name);
        }

        public static MvcHtmlString ActionImage(this HtmlHelper html, string imageUrl,
               string action, string controller, object routeValues, object htmlAttributes)
        {
            var urlHelper = new UrlHelper(html.ViewContext.RequestContext);
            var link = new TagBuilder("a");
            link.Attributes.Add("href", urlHelper.Action(action, controller, routeValues));
            var img = new TagBuilder("img");
            img.Attributes.Add("src", imageUrl);
            img.Attributes.Add("alt", action);
            link.InnerHtml = img.ToString(TagRenderMode.SelfClosing);
            return MvcHtmlString.Create(link.ToString(TagRenderMode.Normal));
        }

        public static MvcHtmlString Email(this HtmlHelper html, string name)
        {
            return html.Email(name, string.Empty);
        }

        public static MvcHtmlString Email(this HtmlHelper html, string name, string value)
        {
            var tb = new TagBuilder("input");
            tb.Attributes.Add("type", "email");
            tb.Attributes.Add("name", name);
            tb.Attributes.Add("value", value);
            tb.GenerateId(name);
            return MvcHtmlString.Create(tb.ToString(TagRenderMode.SelfClosing));
        }

        public static MvcHtmlString EmailFor<TModel, TProperty>(this HtmlHelper<TModel> html,
               Expression<Func<TModel, TProperty>> expression)
        {
            var name = GetFullPropertyName(expression);
            var value = string.Empty;

            if (html.ViewContext.ViewData.Model != null)
                value = expression.Compile()((TModel)html.ViewContext.ViewData.Model).ToString();

            return html.Email(name, value);
        }

        static string GetFullPropertyName<T, TProperty>(Expression<Func<T, TProperty>> exp)
        {
            MemberExpression memberExp;

            if (!TryFindMemberExpression(exp.Body, out memberExp))
                return string.Empty;

            var memberNames = new Stack<string>();

            do
            {
                memberNames.Push(memberExp.Member.Name);
            }
            while (TryFindMemberExpression(memberExp.Expression, out memberExp));

            return string.Join(".", memberNames.ToArray());
        }

        static bool TryFindMemberExpression(Expression exp, out MemberExpression memberExp)
        {
            memberExp = exp as MemberExpression;

            if (memberExp != null)
                return true;

            if (IsConversion(exp) && exp is UnaryExpression)
            {
                memberExp = ((UnaryExpression)exp).Operand as MemberExpression;

                if (memberExp != null)
                    return true;
            }

            return false;
        }

        static bool IsConversion(Expression exp)
        {
            return (exp.NodeType == ExpressionType.Convert || exp.NodeType == ExpressionType.ConvertChecked);
        }

        public static MvcHtmlString LocalizationFor<TModel, TProperty>(this HtmlHelper<TModel> html, Expression<Func<TModel, TProperty>> expression, object key)
        {
            var data = ModelMetadata.FromLambdaExpression<TModel, TProperty>(expression, html.ViewData);
            if (data.AdditionalValues.ContainsKey("localized") && (bool)data.AdditionalValues["localized"])
            {
                var fieldName = ExpressionHelper.GetExpressionText(expression);
                var modelName = html.ViewData.ModelMetadata.ModelType.Name;
                var urlHelper = new UrlHelper(html.ViewContext.RequestContext);
                string returnUrl = html.ViewContext.RequestContext.HttpContext.Request.Url.LocalPath;
                var link = new TagBuilder("a");
                link.Attributes.Add("href", urlHelper.Action("Edit", "Localization", new { locale = CultureInfo.CurrentCulture.LCID, table = modelName, column = fieldName, key = key.ToString(), returnUrl = returnUrl}));
                link.Attributes.Add("class", "localization");
                link.InnerHtml = "Локализирай";
                return MvcHtmlString.Create(link.ToString(TagRenderMode.Normal));
            }

            return new MvcHtmlString("");
        }
    }
