using System;
using System.Linq;
using System.Xml;

using Kesco.Lib.Win.Data.DALC.Documents.Search.Patterns;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Message.FromTo
{
	/// <summary>
	/// Поиск по сотрудникам, отправившим и получившим сообщения за период.
	/// </summary>
	[Option("Message.FromTo", typeof(FromTo))]
	public class FromTo : SearchOption
	{
		private FromTo_Date oWhen;
		private FromTo_Employees oWho;

		protected FromTo(XmlElement el) : base(el)
		{
			XmlElement el0;

			el0 = (XmlElement)el.OwnerDocument.SelectSingleNode("Options/Option[@name='Message.FromTo.Date']");

			if (!(el0 is null))
				oWhen = (FromTo_Date)CreateOption(el0);

			el0 = (XmlElement)el.OwnerDocument.SelectSingleNode("Options/Option[@name='Message.FromTo.Employees']");

			if (!(el0 is null))
				oWho = (FromTo_Employees)CreateOption(el0);

			htmlPrefix = Resources.GetString("htmlPrefix");
		}

		public override string GetHTML()
		{
			return base.GetHTML();
		}

		public override string GetText()
		{
			return $"{Resources.GetString("htmlPrefix")} {MakeMainText()}";
		}

		private string MakeMainText()
		{
			var whoText = oWho?.GetSubText();
			var whenText = oWhen?.GetSubText();

			var res = new string[] { whoText, whenText };

			return res.Where(x => !string.IsNullOrEmpty(x)).Aggregate((accum, curr) => $"{accum}, {curr}");
		}

		public override string GetSQL(bool throwOnError)
		{
			try
			{
				var res =
					$"EXISTS{Environment.NewLine}" +
					$"(SELECT * FROM dbo.vwСообщения TV WITH(NOLOCK){Environment.NewLine}" +
					$"WHERE TV.КодДокумента=T0.КодДокумента";

				if (!(oWhen is null) && oWhen.Mode != MinMaxOption.Modes.None)
				{
					var sqlCondition2 = oWhen.GetSQLCondition2("TV.Отправлено");
					res =
						$"{res}{Environment.NewLine}" +
						$"AND{Environment.NewLine}" +
						$"{sqlCondition2}";
				}

				if (!(oWho is null) && !(string.IsNullOrEmpty(oWho.Value) && string.IsNullOrEmpty(oWho.Value2)))
				{
					var subSql = oWho.GetSubSQL(true);

					if (!string.IsNullOrEmpty(subSql))
					{
						res =
							$"{res}{Environment.NewLine}" +
							$"AND{Environment.NewLine}" +
							$"({subSql})";
					}
				}

				return $"{res})";
			}
			catch (Exception ex)
			{
				if (throwOnError)
					throw ex;
				
				return null;
			}
		}
	}
}