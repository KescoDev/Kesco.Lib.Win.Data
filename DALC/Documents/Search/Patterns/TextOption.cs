using System.Resources;
using System.Text.RegularExpressions;
using System.Xml;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Patterns
{
	/// <summary>
	/// Summary description for TextOption.
	/// </summary>
	public class TextOption : ValueOption
	{
		protected string description;

		public enum Modes
		{
			Contains,
			BeginsWith,
			EndWith,
			BeginOrEndWith
		}

		public TextOption(XmlElement el) : base(el)
		{
			var resources = new ResourceManager(typeof(TextOption));
			emptyValueText = resources.GetString("emptyValueText");
			htmlPostfix = string.Empty;
			shortTextPrefix = string.Empty;
			shortTextPostfix = string.Empty;
			textItemPrefix = "\"";
			textItemPostfix = "\"";
			description = GetDescription();
		}

		public virtual Modes Mode
		{
			get { return el.GetAttribute("mode").ToLower().Equals("intext") ? Modes.Contains : Modes.BeginsWith; }
		}

		public virtual string GetSQLCondition2(string field)
		{
			return GetSQLCondition(field);
		}

		protected override string GetSQLCondition(string field)
		{
			string val = SearchOptionsHandler.PrepareTextParameter(Value).Trim();
			
			switch(Mode)
			{
				case Modes.Contains:
					return $"{field} LIKE '%{Regex.Replace(val, "[ ]{1,}", "%")}%'";
				default:
					return $"(' '+{field}) LIKE '{Regex.Replace($" {val}", "[ ]{1,}", "% ")}%'";
			}
		}

		private string GetDescription()
		{
			string description = string.Empty;
			var resources = new ResourceManager(typeof(TextOption));

			switch (Mode)
			{
				case Modes.EndWith:
					description = resources.GetString("EndingWith");
					break;
				case Modes.BeginOrEndWith:
					description = resources.GetString("StartingOrEndingWith");
					break;
				case Modes.Contains:
					description = resources.GetString("Containing");
					break;
				case Modes.BeginsWith:
					description = resources.GetString("StartingWith");
					break;
			}

			return description;
		}

		public override string GetHTML()
		{
			string value = string.IsNullOrEmpty(Value) ? emptyValueText : GetItemText(Value);
			var res = $"{htmlPrefix} {description} {htmlLinkPrefix}{htmlItemPrefix}{value}{htmlItemPostfix}{htmlLinkPostfix}{htmlPostfix}";

			return res;
		}

		public override string GetText()
		{
			if (string.IsNullOrEmpty(Value))
			{
				return string.Empty;
			}

			string value = GetItemText(Value);

			if (!string.IsNullOrEmpty(htmlItemPostfix))
			{
				htmlItemPostfix = $" {htmlItemPostfix}";
			}

			var res = $"{htmlPrefix} {description} {textItemPrefix}{value}{textItemPostfix}{htmlPostfix}";
			
			return res;
		}

		public override string GetShortText()
		{
			if (string.IsNullOrEmpty(Value))
			{
				return string.Empty;
			}

			string value = GetItemText(Value);

			if (!string.IsNullOrEmpty(shortTextPostfix))
			{
				shortTextPostfix = $" {shortTextPostfix}";
			}

			var res = $"{shortTextPrefix} {description} {textItemPrefix}{value}{textItemPostfix}{shortTextPostfix}";

			return res;
		}
	}
}