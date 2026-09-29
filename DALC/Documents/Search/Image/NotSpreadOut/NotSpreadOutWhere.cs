using System.Xml;
using Kesco.Lib.Win.Data.DALC.Documents.Search.Patterns;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Image.NotSpreadOut
{
	/// <summary>
	/// Summary description for место не распространения изображения документа.
	/// </summary>
	[Option("Image.NotSpreadOutWhere", typeof(NotSpreadOutWhere), typeof(NotSpreadOut), 4)]
	public class NotSpreadOutWhere : TextOption
	{
		protected NotSpreadOutWhere(XmlElement el)
		    : base(el)
		{
			htmlPrefix = Resources.GetString("htmlPrefix");
			shortTextPrefix = Resources.GetString("shortTextPrefix");
		}

		public override string GetSQLCondition2(string field)
		{
			string val = SearchOptionsHandler.PrepareTextParameter(Value).Trim();
			string res;

			switch (Mode)
			{
				case Modes.Contains:
					res = $"{field} LIKE '%{val}%'";
					break;
				default:
					res = $"{field} LIKE '{val}%'";
					break;
			}

			return res;
		}

		public override bool OpenWindow()
		{
			return false;
		}

		public override string GetSQL(bool throwOnError)
		{
			return null;
		}

		public override string GetText()
		{
			return string.Empty;
		}

		public string GetSubText()
		{
			var res = string.IsNullOrEmpty(Value) ? emptyValueText : GetItemText(Value);
			res = $"{shortTextPrefix} {description} {res}";

			return res;
		}

		public override string GetShortText()
		{
			return string.Empty;
		}
	}
}