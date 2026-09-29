using System;
using System.Linq;
using System.Xml;
using Kesco.Lib.Win.Data.DALC.Documents.Search.Patterns;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Image.NotSpreadOut
{
	//полностью эквивалентно классу SpreadOut, только изменён метод GetSQL (добавлено "NOT" в префикс) и субопции (и их атрибуты) с префиксом NOT
	[Option("Image.NotSpreadOut", typeof(NotSpreadOut))]
	public class NotSpreadOut : SearchOption
	{
		private readonly NotSpreadOutWho oWho;
		private readonly NotSpreadOutWhen oWhen;
		private readonly NotSpreadOutHow oHow;
		private readonly NotSpreadOutWhere oWhere;

		protected NotSpreadOut(XmlElement el)
		    : base(el)
		{
			XmlElement el0;

			el0 = (XmlElement)el.OwnerDocument.SelectSingleNode("Options/Option[@name='Image.NotSpreadOutWho']");

			if (!(el0 is null))
				oWho = (NotSpreadOutWho)CreateOption(el0);

			el0 = (XmlElement)el.OwnerDocument.SelectSingleNode("Options/Option[@name='Image.NotSpreadOutWhen']");

			if (!(el0 is null))
				oWhen = (NotSpreadOutWhen)CreateOption(el0);

			el0 = (XmlElement)el.OwnerDocument.SelectSingleNode("Options/Option[@name='Image.NotSpreadOutHow']");

			if (!(el0 is null))
				oHow = (NotSpreadOutHow)CreateOption(el0);

			el0 = (XmlElement)el.OwnerDocument.SelectSingleNode("Options/Option[@name='Image.NotSpreadOutWhere']");

			if (!(el0 is null))
				oWhere = (NotSpreadOutWhere)CreateOption(el0);

			htmlPrefix = Resources.GetString("htmlPrefix");
		}

		public override string GetHTML()
		{
			return base.GetHTML();
		}

		private string GetPartialSql(string prefix, string whenFieldName, string whereFieldName, string whoFieldName)
		{
			var res = prefix;

			if (!(oWhen is null) && oWhen.Mode != MinMaxOption.Modes.None)
			{
				var whenCondition = oWhen.GetSQLCondition2(whenFieldName);
				res =
					$"{res}{Environment.NewLine}" +
					$"AND{Environment.NewLine}" +
					$"({whenCondition})";
			}

			if (!(oWhere is null) && !string.IsNullOrEmpty(oWhere.Value))
			{
				var whereCondition = oWhere.GetSQLCondition2(whereFieldName);
				res =
					$"{res}{Environment.NewLine}" +
					$"AND{Environment.NewLine}" +
					$"({whereCondition})";
			}

			if (!(oWho is null) && oWho.GetValues(false).Length > 0)
			{
				if (oWho.Mode == ListOption.Modes.OR)
				{
					res =
						$"{res}{Environment.NewLine}" +
						$"AND{Environment.NewLine}" +
						$"({oWho.GetSQLCondition2(whoFieldName)})))";
				}
				else
				{
					res = oWho.GetSQLCondition2(
						$"{res}{Environment.NewLine}" +
						$"AND{Environment.NewLine}" +
						$"{whoFieldName}))");
				}
			}
			else
			{
				res = $"{res}))";
			}

			return res;
		}

		private string GetEmailSql(bool condition)
		{
			if (!condition)
			{
				return string.Empty;
			}

			var prefix =
				$"(EXISTS{Environment.NewLine}" +
				$"(SELECT КодИзображенияДокумента, КодСотрудника Кто, Email Куда, ВремяОтправки Когда, 'Email' Транспорт FROM logEmail T1_1 (NOLOCK){Environment.NewLine}" +
				$"WHERE T1_1.КодИзображенияДокумента = T1.КодИзображенияДокумента";

			var whenFieldName = "T1_1.ВремяОтправки";
			var whereFieldName = "T1_1.Email";
			var whoFieldName = "T1_1.КодСотрудника =@VAL";

			return GetPartialSql(prefix, whenFieldName, whereFieldName, whoFieldName);
		}

		private string GetDownloadedSql(bool condition)
		{
			if (!condition)
			{
				return string.Empty;
			}

			var prefix =
				$"(EXISTS{Environment.NewLine}" +
				$"(SELECT КодИзображенияДокумента, КодСотрудника Кто, Путь Куда, ВремяСохранения Когда, 'SaveDisk' Транспорт FROM logSaveDisk T1_2 (NOLOCK){Environment.NewLine}" +
				$"WHERE T1_2.КодИзображенияДокумента = T1.КодИзображенияДокумента";

			var whenFieldName = "T1_2.ВремяСохранения";
			var whereFieldName = "T1_2.Путь";
			var whoFieldName = "T1_2.КодСотрудника =@VAL";

			return GetPartialSql(prefix, whenFieldName, whereFieldName, whoFieldName);
		}

		private string GetPrintedSql(bool condition)
		{
			if (!condition)
			{
				return string.Empty;
			}

			var prefix =
				$"(EXISTS{Environment.NewLine}" +
				$"(SELECT КодИзображенияДокумента, КодСотрудника Кто, Принтер Куда, ВремяПечати Когда, 'Print' Транспорт FROM logPrint T1_3 (NOLOCK){Environment.NewLine}" +
				$"WHERE T1_3.КодИзображенияДокумента = T1.КодИзображенияДокумента";

			var whenFieldName = "T1_3.ВремяПечати";
			var whereFieldName = "T1_3.Принтер";
			var whoFieldName = "T1_3.КодСотрудника =@VAL";

			return GetPartialSql(prefix, whenFieldName, whereFieldName, whoFieldName);
		}

		private string GetFaxedSql(bool condition)
		{
			if (!condition)
			{
				return string.Empty;
			}

			var prefix =
				$"(EXISTS{Environment.NewLine}" +
				$"(SELECT КодИзображенияДокумента, Изменил Кто, АдресПолучателя Куда, ВремяКонцаПередачи Когда, 'Fax' Транспорт FROM vwlogFax T1_4 (NOLOCK){Environment.NewLine}" +
				$"INNER JOIN Факсы_ИзображенияДокументов T1_41 ON T1_4.КодФакса = T1_41.КодФакса{Environment.NewLine}" +
				$"WHERE T1_4.Direction = 2{Environment.NewLine}" +//Direction=2 -- отправлено
				$"AND{Environment.NewLine}" +
				$"КодИзображенияДокумента = T1.КодИзображенияДокумента";

			var whenFieldName = "T1_4.ВремяКонцаПередачи";
			var whereFieldName = "T1_4.АдресПолучателя";
			var whoFieldName = "T1_4.Изменил =@VAL";

			return GetPartialSql(prefix, whenFieldName, whereFieldName, whoFieldName);
		}

		public override string GetSQL(bool throwOnError)
		{
			var res = string.Empty;

			if (!(oHow is null))
			{
				res =
					$"NOT EXISTS{Environment.NewLine}" +//добавлено "NOT" к такому же префиксу метода GetSQL класса SpreadOut
					$"(SELECT * FROM Документы.dbo.vwИзображенияДокументов T1 (NOLOCK){Environment.NewLine}" +
					$"WHERE T1.КодДокумента = T0.КодДокумента{Environment.NewLine}" +
					$"AND{Environment.NewLine}";

				oHow.SetTransportValues();

				var emailedSql = GetEmailSql(oHow.Emailed);
				var downloadedSql = GetDownloadedSql(oHow.Downloaded);
				var printedSql = GetPrintedSql(oHow.Printed);
				var faxedSql = GetFaxedSql(oHow.Faxed);

				var spreadOuts = new string[] { emailedSql, downloadedSql, printedSql, faxedSql };

				var spreadOut = spreadOuts
					.Where(x => !string.IsNullOrEmpty(x))
					.Aggregate((acc, current) => $"{acc}{Environment.NewLine}OR{Environment.NewLine}{current}");

				return $"{res}{Environment.NewLine}({spreadOut}))";
			}

			return res;
		}

		public override string GetText()
		{
			return $"{Resources.GetString("Meta.Description")} {MakeMainText()}";
		}

		private string MakeMainText()
		{
			var whoText = oWho?.GetSubText();
			var whenText = oWhen?.GetSubText();
			var howText = oHow?.GetSubText();
			var whereText = oWhere?.GetSubText();

			var res = new string[] { whoText, whenText, howText, whereText };

			return res.Where(x => !string.IsNullOrEmpty(x)).Aggregate((accum, curr) => $"{accum}, {curr}");
		}
	}
}