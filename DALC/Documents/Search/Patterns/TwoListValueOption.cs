using System;
using System.Linq;
using System.Resources;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Xml;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Patterns
{
	/// <summary>
	/// Summary description for TwoValueOption.
	/// </summary>
	public class TwoListValueOption : ListOption
	{
		protected string htmlSplitter;
		protected string htmlSplitter2;
		protected string shortTextSplitter;
		protected string emptyValueText2;
		protected string htmlLinkPrefix2;

		protected TwoListValueOption(XmlElement el) : base(el)
		{
			htmlLinkPrefix2 = "[<A href=#" + Meta.Name + ";Value2>";
		}

		public string Value2 => el.GetAttribute("value2");

		public virtual void SetValue2(string newValue)
		{
			string s = newValue.Trim();

			if (string.IsNullOrEmpty(s))
			{
				el.RemoveAttribute("value2");
			}
		
			el.SetAttribute("value2", s);
		}

		private string GetFlattenValue(string[] values, string emptyText, string itemPrefix = null, string itemPostfix = null)
		{
			if (itemPrefix is null)
			{
				itemPrefix = htmlItemPrefix;
			}
			if (itemPostfix is null)
			{
				itemPostfix = htmlItemPostfix;
			}

			if (values.Any())
			{
				var res = values
					.Select(x => $"{itemPrefix}{GetItemText(x)}{itemPostfix}")
					.Aggregate((current, t) => $"{current}{andorLocal}{t}");

				return res;
			}

			return $"{itemPrefix}{emptyText}{itemPostfix}";
		}

		public override string GetHTML()
		{
			string[] values = GetValues(false);
			string[] values2 = GetValues2(false);

			var flattenValue = GetFlattenValue(values, emptyValueText);
			var flattenValue2 = GetFlattenValue(values2, emptyValueText2);
			var hPrefix = values.Length > 1 ? htmlPrefix2 : htmlPrefix;
			var hSplitter = values2.Length > 1 ? htmlSplitter2 : htmlSplitter;

			var res = 
				$"{hPrefix}: {htmlLinkPrefix}{flattenValue}{htmlLinkPostfix} " +
				$"{hSplitter}: {htmlLinkPrefix2}{flattenValue2}{htmlLinkPostfix}{htmlPostfix}";

			return res;
		}

		public override string GetText()
		{
			string[] values = GetValues(false);
			string[] values2 = GetValues2(false);
			var flattenValue = GetFlattenValue(values, emptyValueText);
			var flattenValue2 = GetFlattenValue(values2, emptyValueText2);

			var res = 
				$"{htmlPrefix}{textItemPrefix}{flattenValue}{textItemPostfix}" +
				$"{htmlSplitter}{textItemPrefix}{flattenValue2}{textItemPostfix}{htmlPostfix}";
			
			return res;
		}

		public override string GetShortText()
		{
			return string.IsNullOrEmpty(Value)
				   ? string.Empty
				   : shortTextPrefix + textItemPrefix + GetItemsText(3, "", "") + textItemPostfix +
				     shortTextSplitter +
				     textItemPrefix + GetItemsText2(3, "", "") + textItemPostfix + shortTextPostfix;
		}

		public virtual string GetSubText()
		{
			string[] values = GetValues(false);
			string[] values2 = GetValues2(false);
			var flattenValue = GetFlattenValue(values, emptyValueText, string.Empty, string.Empty);
			var flattenValue2 = GetFlattenValue(values2, emptyValueText2, string.Empty, string.Empty);
			var prefix = values.Any() ? shortTextPrefix : string.Empty;
			var splitter = values2.Any() ? shortTextSplitter : string.Empty;

			var res =
				$"{prefix} {textItemPrefix}{flattenValue}{textItemPostfix} " +
				$"{splitter} {textItemPrefix}{flattenValue2}{textItemPostfix}";

			return res;
		}

		protected string GetSQLConditionFor2(string pattern)
		{
			string[] values2 = GetValues2(false);

			if (values2.Any())
			{
				var res = values2
					.Select(x => $"({pattern.Replace("@VAL", GetSQLParameter(x))})")
					.Aggregate((current, t) => $"{current}{Environment.NewLine}{andorBasic}{Environment.NewLine}{t}");
				return res;
			}

			return string.Empty;
		}

		public string[] GetValues2(bool throwOnError)
		{
			if (Value2.Length == 0)
				return new string[] { };

			string[] S = Value2.Split(',');

			foreach (string t in S.Where(t => mask != null && !Regex.IsMatch(t, mask, RegexOptions.IgnoreCase)))
				if (throwOnError)
				{
					var resources = new ResourceManager(typeof(ListOption));
					throw new Exception(resources.GetString("GetValues") + mask + ".");
				}
				else
					return new string[] { };

			return S;
		}

		public string GetItemsText2(int maxNumber, string itemPrefix, string itemPostfix)
		{
			string[] val = GetValues2(false);

			string s = "";
			var resources = new ResourceManager(typeof(ListOption));
			string w = (Mode == Modes.AND ? resources.GetString("And") : resources.GetString("Or"));
			string ate = resources.GetString("Other");
			for (int i = 0; i < val.Length; i++)
			{
				if (i < maxNumber || maxNumber == -1)
					s += (s.Length > 0 ? w : "") + itemPrefix + GetItemText(val[i]) + itemPostfix;
				else if (i == maxNumber)
					s += w + ate;
			}
			return s;
		}
	}
}