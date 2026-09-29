using System;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search
{
	/// <summary>
	/// исправление для уже не используемых опций поиска
	/// </summary>
	public static class RepairOldSearchOptions
	{
		public static string Repair(string xml)
		{
			xml = RepairAllSpreadOutSearchOptions(xml);
			return xml;
		}

		public static string RepairAllSpreadOutSearchOptions(string xml)
		{
			xml = RepairOldImageSentSearchOption(xml);
			xml = RepairOldImageEmailedSearchOption(xml);
			xml = RepairOldImageDownloadedSearchOption(xml);
			xml = RepairOldImagePrintedSearchOption(xml);
			xml = RepairOldImageFaxedSearchOption(xml);
			xml = RepairOldImageNotEmailedSearchOption(xml);
			xml = RepairOldImageNotDownloadedSearchOption(xml);
			xml = RepairOldImageNotPrintedSearchOption(xml);
			xml = RepairOldImageNotFaxedSearchOption(xml);
			xml = RepairOldImageNotSentSearchOption(xml);

			return xml;
		}

		private static string RepairOldImageSentSearchOption(string xml)
		{
			var howValue = 9;
			var mainOld = "\"Image.Send\"";
			var whoOld = "\"Image.Отправитель\"";
			var whenOld = "\"Image.ДатаОтправки\"";
			var howOld = "\"Image.ТипОтправки\"";

			var res = RepairOldImageSpreadOutSearchOption(xml, howValue, mainOld, whoOld, whenOld, null, howOld);
			return res;
		}

		private static string RepairOldImageEmailedSearchOption(string xml)
		{
			var howValue = 1;
			var mainOld = "\"Image.Email\"";
			var whoOld = "\"Image.СубъектОтправкиЭлПочты\"";
			var whenOld = "\"Image.ДатаОтправкиЭлПочты\"";
			var whereOld = "\"Image.АдресЭлПочты\"";

			var res = RepairOldImageSpreadOutSearchOption(xml, howValue, mainOld, whoOld, whenOld, whereOld);
			return res;
		}

		private static string RepairOldImageDownloadedSearchOption(string xml)
		{
			var howValue = 2;
			var mainOld = "\"Image.Download\"";
			var whoOld = "\"Image.СубъектВыгрузкиВфайл\"";
			var whenOld = "\"Image.ДатаВыгрузкиВфайл\"";

			var res = RepairOldImageSpreadOutSearchOption(xml, howValue, mainOld, whoOld, whenOld);
			return res;
		}

		private static string RepairOldImagePrintedSearchOption(string xml)
		{
			var howValue = 4;
			var mainOld = "\"Image.Print\"";
			var whoOld = "\"Image.СубъектОтправкиНаПринтер\"";
			var whenOld = "\"Image.ДатаОтправкиНаПринтер\"";

			var res = RepairOldImageSpreadOutSearchOption(xml, howValue, mainOld, whoOld, whenOld);
			return res;
		}

		private static string RepairOldImageFaxedSearchOption(string xml)
		{
			var howValue = 8;
			var mainOld = "\"Image.Fax\"";
			var whoOld = "\"Image.СубъектОтправкиФакса\"";
			var whenOld = "\"Image.ДатаОтправкиФакса\"";

			var res = RepairOldImageSpreadOutSearchOption(xml, howValue, mainOld, whoOld, whenOld);
			return res;
		}

		private static string RepairOldImageNotSentSearchOption(string xml)
		{
			var howValue = 9;
			var mainOld = "\"Image.NotSend\"";
			var whoOld = "\"Image.НеОтправлялось\"";
			var whenOld = "\"Image.ДатаНеОтправлялось\"";

			var res = RepairOldImageNotSpreadOutSearchOption(xml, howValue, mainOld, whoOld, whenOld);
			return res;
		}

		private static string RepairOldImageNotEmailedSearchOption(string xml)
		{
			var howValue = 1;
			var mainOld = "\"Image.NotEmail\"";
			var whoOld = "\"Image.СубъектНеОтправкиЭлПочты\"";
			var whenOld = "\"Image.ДатаНеОтправкиЭлПочты\"";

			var res = RepairOldImageNotSpreadOutSearchOption(xml, howValue, mainOld, whoOld, whenOld);
			return res;
		}

		private static string RepairOldImageNotDownloadedSearchOption(string xml)
		{
			var howValue = 2;
			var mainOld = "\"Image.NotDownload\"";
			var whoOld = "\"Image.СубъектНеВыгрузкиВфайл\"";
			var whenOld = "\"Image.ДатаНеВыгрузкиВфайл\"";

			var res = RepairOldImageNotSpreadOutSearchOption(xml, howValue, mainOld, whoOld, whenOld);
			return res;
		}

		private static string RepairOldImageNotPrintedSearchOption(string xml)
		{
			var howValue = 4;
			var mainOld = "\"Image.NotPrint\"";
			var whoOld = "\"Image.СубъектНеОтправкиНаПринтер\"";
			var whenOld = "\"Image.ДатаНеОтправкиНаПринтер\"";

			var res = RepairOldImageNotSpreadOutSearchOption(xml, howValue, mainOld, whoOld, whenOld);
			return res;
		}

		private static string RepairOldImageNotFaxedSearchOption(string xml)
		{
			var howValue = 8;
			var mainOld = "\"Image.NotFax\"";
			var whoOld = "\"Image.СубъектНеОтправкиФакса\"";
			var whenOld = "\"Image.ДатаНеОтправкиФакса\"";

			var res = RepairOldImageNotSpreadOutSearchOption(xml, howValue, mainOld, whoOld, whenOld);
			return res;
		}

		private static string RepairOldImageSpreadOutSearchOption(
			string xml, int howValue, 
			string mainOld, string whoOld, string whenOld, string whereOld = null, string howOld = null)
		{
			var mainNew = "\"Image.SpreadOut\"";
			var whoNew = "\"Image.SpreadOutWho\"";
			var whenNew = "\"Image.SpreadOutWhen\"";
			var whereNew = "\"Image.SpreadOutWhere\"";
			var howNew = "\"Image.SpreadOutHow\"";

			var res = RepairOldImageSearchOption(
				xml, howValue, 
				mainNew, whoNew, whenNew, whereNew, howNew, 
				mainOld, whoOld, whenOld, whereOld, howOld);
			return res;
		}

		private static string RepairOldImageNotSpreadOutSearchOption(
			string xml, int howValue, 
			string mainOld, string whoOld, string whenOld, string whereOld = null, string howOld = null)
		{
			var mainNew = "\"Image.NotSpreadOut\"";
			var whoNew = "\"Image.NotSpreadOutWho\"";
			var whenNew = "\"Image.NotSpreadOutWhen\"";
			var whereNew = "\"Image.NotSpreadOutWhere\"";
			var howNew = "\"Image.NotSpreadOutHow\"";

			var res = RepairOldImageSearchOption(
				xml, howValue, 
				mainNew, whoNew, whenNew, whereNew, howNew, 
				mainOld, whoOld, whenOld, whereOld, howOld);
			return res;
		}

		private static string InsertPattern(string mainText, string patternIndication, string placeToInsertBefore, string textToInsert)
		{
			var oldPatternIndex = mainText.IndexOf(patternIndication);

			while (oldPatternIndex > 0)
			{
				var insertIndex = mainText.IndexOf(placeToInsertBefore, oldPatternIndex + patternIndication.Length);

				if (insertIndex > 0)
				{
					mainText = mainText.Insert(insertIndex, textToInsert);
				}

				oldPatternIndex = mainText.IndexOf(patternIndication, insertIndex + textToInsert.Length);
			}

			return mainText;
		}

		private static string ReplaceValue(string mainText, string nameOld, Func<string, string> getNewValue)
		{
			var nameOldIndex = mainText.IndexOf(nameOld);
			var valueName = "value";

			while (nameOldIndex > 0 && nameOldIndex < mainText.Length)
			{
				var openIndex = mainText.LastIndexOf("<", nameOldIndex) + 1;
				var closeIndex = mainText.IndexOf("/>", nameOldIndex + nameOld.Length);

				if (openIndex < 0 || closeIndex < 0)
				{
					return mainText;
				}

				var valueNameIndex = mainText.IndexOf(valueName, openIndex);

				if (valueNameIndex < 0 || valueNameIndex > closeIndex)
				{
					var newValue = getNewValue(string.Empty);
					mainText = mainText.Insert(nameOldIndex + nameOld.Length, $" {valueName}=\"{newValue}\"");
				}
				else
				{
					var valueStartIndex = mainText.IndexOf("\"", valueNameIndex + valueName.Length) + 1;

					if (valueStartIndex > 0 && valueStartIndex < closeIndex)
					{
						var valueEndIndex = mainText.IndexOf("\"", valueStartIndex + 1);

						if (valueEndIndex > 0 && valueEndIndex < closeIndex)
						{
							var oldValue = mainText.Substring(valueStartIndex, valueEndIndex - valueStartIndex).Trim();
							var newValue = getNewValue(oldValue);
							mainText = $"{mainText.Substring(0, valueStartIndex)}{newValue}{mainText.Substring(valueEndIndex)}";
						}
						else
						{
							return mainText;
						}
					}
					else
					{
						return mainText;
					}
				}

				nameOldIndex = mainText.IndexOf(nameOld, closeIndex + 2);
			}

			return mainText;
		}

		private static string GetNewSendType(string oldSendType)
		{
			switch (oldSendType)
			{
				case "":
				case "0":
				case "3":
					return "9";
				case "1":
					return "8";
				case "2":
					return "1";
				default:
					return "0";
			}
		}

		private static string RepairOldImageSearchOption(
			string xml, int howValue, 
			string mainNew, string whoNew, string whenNew, string whereNew, string howNew, 
			string mainOld, string whoOld, string whenOld, string whereOld = null, string howOld = null)
		{
			if (!string.IsNullOrEmpty(xml))
			{
				var hasMainOld = xml.Contains(mainOld);
				var hasWhoOld = xml.Contains(whoOld);
				var hasWhenOld = xml.Contains(whenOld);
				var hasWhereOld = !string.IsNullOrEmpty(whereOld) && xml.Contains(whereOld);
				var hasHowOld = !string.IsNullOrEmpty(howOld) && xml.Contains(howOld);

				if (!hasMainOld && !hasWhoOld && !hasWhenOld && !hasWhereOld && !hasHowOld)
				{
					return xml;
				}

				var patternToInsert = string.Empty;

				if (!hasMainOld)
				{
					patternToInsert =
						$"{patternToInsert}/>" +
						$"<Option name={mainNew} open=\"false\" ";
				}

				if (!hasWhoOld)
				{
					patternToInsert =
						$"{patternToInsert}/>" +
						$"<Option name={whoNew} ";
				}

				if (!hasWhenOld)
				{
					patternToInsert =
						$"{patternToInsert}/>" +
						$"<Option name={whenNew} ";
				}

				if (!hasHowOld)
				{
					patternToInsert =
						$"{patternToInsert}/>" +
						$"<Option name={howNew} open=\"false\" value=\"{howValue}\" ";
				}

				if (!hasWhereOld)
				{
					patternToInsert =
						$"{patternToInsert}/>" +
						$"<Option name={whereNew} ";
				}

				xml =
					hasMainOld ?
					InsertPattern(xml, mainOld, "/>", patternToInsert) :
					hasWhoOld ?
					InsertPattern(xml, whoOld, "/>", patternToInsert) :
					hasWhenOld ?
					InsertPattern(xml, whenOld, "/>", patternToInsert) :
					xml;

				xml = xml.Replace(mainOld, mainNew);
				xml = xml.Replace(whoOld, whoNew);
				xml = xml.Replace(whenOld, whenNew);

				if (hasHowOld)
				{
					xml = ReplaceValue(xml, howOld, GetNewSendType);
					xml = xml.Replace(howOld, howNew);
				}

				if (hasWhereOld)
				{
					xml = xml.Replace(whereOld, whereNew);
				}
			}

			return xml;
		}
	}
}