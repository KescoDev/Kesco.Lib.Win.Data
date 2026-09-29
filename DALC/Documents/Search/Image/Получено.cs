using System;
using System.Xml;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Image
{
	/// <summary>
	/// Summary параметры для опции "получено по факсу".
	/// </summary>
	[Option("Image.Получено", typeof(Получено))]
	public class Получено : SearchOption
	{
		protected Получено(XmlElement el) : base(el)
		{
			NegativeOption = new[] { "Не было получено по факсу" };
			shortTextPrefix = Resources.GetString("shortTextPrefix");
			shortTextPostfix = string.Empty;

			htmlPrefix = Resources.GetString("htmlPrefix");
			htmlPostfix = string.Empty;
		}


		public override string GetSQL(bool throwOnError)
		{
			var res =
				$"EXISTS{Environment.NewLine}" +
				$"(SELECT * FROM Документы.dbo.vwИзображенияДокументов T1 (NOLOCK){Environment.NewLine}" +
				$"WHERE T1.КодДокумента = T0.КодДокумента{Environment.NewLine}" +
				$"AND{Environment.NewLine}";

			var prefix =
				$"(EXISTS{Environment.NewLine}" +
				$"(SELECT КодИзображенияДокумента, Изменил Кто, АдресПолучателя Куда, ВремяКонцаПередачи Когда, 'Fax' Транспорт FROM vwlogFax T1_4 (NOLOCK){Environment.NewLine}" +
				$"INNER JOIN Факсы_ИзображенияДокументов T1_41 ON T1_4.КодФакса = T1_41.КодФакса{Environment.NewLine}" +
				$"WHERE T1_4.Direction = 1{Environment.NewLine}" +//Direction=1 -- получено
				$"AND{Environment.NewLine}" +
				$"КодИзображенияДокумента = T1.КодИзображенияДокумента";

			return $"{res}{prefix})))";
		}
	}
}