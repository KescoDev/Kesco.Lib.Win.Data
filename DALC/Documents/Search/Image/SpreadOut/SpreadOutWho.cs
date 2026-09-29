using System.Xml;
using Kesco.Lib.Win.Data.DALC.Documents.Search.Patterns;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Image.SpreadOut
{
	/// <summary>
	/// Summary description for Субъект распространения изображения документа.
	/// </summary>
	[Option("Image.SpreadOutWho", typeof(SpreadOutWho), typeof(SpreadOut), 1)]
	public class SpreadOutWho : EmployeeListOption
	{
		protected SpreadOutWho(XmlElement el) : base(el)
		{
			shortTextPrefix = Resources.GetString("shortTextPrefix");
			htmlPrefix = Resources.GetString("htmlPrefix");
			htmlPrefix2 = Resources.GetString("htmlPrefix2");
		}

		public override string GetSQL(bool throwOnError)
		{
			return null;
		}

		public override string GetText()
		{
			return string.Empty;
		}

		public override string GetSubText()
		{
			return base.GetSubText();
		}

		public override string GetShortText()
		{
			return string.Empty;
		}
	}
}